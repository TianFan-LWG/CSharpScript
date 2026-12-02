using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using CSharpScript.Exceptions;

namespace CSharpScript;

/// <summary>
/// 脚本成员强类型读写委托的构建与静态缓存：
/// 外层按实例类型 ConditionalWeakTable&lt;Type, ...&gt; 弱键分桶，内层以"成员名+方向+泛型形状"为键。
/// 命中时直接返回最终委托，跳过 FindMember 反射查找；未命中才回调查找 MemberInfo 并构建。
/// 开放委托包装与表达式树包装均按实例参数化，可跨实例共享；
/// 值类型实例的闭包绑定（setter 改箱子字段）不可共享，在查找前短路、不进类型级缓存。
/// cacheKey 必须包含成员名、方向与泛型参数类型，保证同键构建结果唯一。
/// </summary>
internal static class MemberAccessor
{
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, object>> GetterCache = new();
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, object>> SetterCache = new();

    public static Func<object?, T> CreateGetter<T>(Type instanceType, string cacheKey, Func<MemberInfo> findMember, object instance)
    {
        if (instanceType.IsValueType)
        {
            return BuildGetter<T>(findMember(), instanceType, instance);
        }

        var bucket = GetterCache.GetValue(instanceType, static t => new ConcurrentDictionary<string, object>(StringComparer.Ordinal));
        return (Func<object?, T>)bucket.GetOrAdd(cacheKey, _ => BuildGetter<T>(findMember(), instanceType, instance));
    }

    public static Action<object?, T> CreateSetter<T>(Type instanceType, string cacheKey, Func<MemberInfo> findMember, object instance)
    {
        if (instanceType.IsValueType)
        {
            return BuildSetter<T>(findMember(), instanceType, instance);
        }

        var bucket = SetterCache.GetValue(instanceType, static t => new ConcurrentDictionary<string, object>(StringComparer.Ordinal));
        return (Action<object?, T>)bucket.GetOrAdd(cacheKey, _ => BuildSetter<T>(findMember(), instanceType, instance));
    }

    private static Func<object?, T> BuildGetter<T>(MemberInfo member, Type instanceType, object instance)
    {
        if (member is PropertyInfo property && typeof(T) == property.PropertyType)
        {
            var getMethod = property.GetMethod
                ?? throw new ScriptInvocationException($"成员 {member.Name} 没有 getter");
            if (getMethod.DeclaringType is { } declaringType && !declaringType.IsValueType)
            {
                return CreateOpenGetter<T>(getMethod).Get;
            }

            var bound = (Func<T>)getMethod.CreateDelegate(typeof(Func<T>), instance);
            return _ => bound();
        }

        var instanceParameter = Expression.Parameter(typeof(object), "instance");
        var body = Expression.Convert(
            Expression.MakeMemberAccess(Expression.Convert(instanceParameter, instanceType), member),
            typeof(T));
        return Expression.Lambda<Func<object?, T>>(body, instanceParameter).Compile();
    }

    private static Action<object?, T> BuildSetter<T>(MemberInfo member, Type instanceType, object instance)
    {
        if (member is PropertyInfo property && typeof(T) == property.PropertyType)
        {
            var setMethod = property.SetMethod
                ?? throw new ScriptInvocationException($"成员 {member.Name} 没有 setter");
            if (setMethod.DeclaringType is { } declaringType && !declaringType.IsValueType)
            {
                return CreateOpenSetter<T>(setMethod).Set;
            }

            var bound = (Action<T>)setMethod.CreateDelegate(typeof(Action<T>), instance);
            return (_, value) => bound(value);
        }

        var instanceParameter = Expression.Parameter(typeof(object), "instance");
        var valueParameter = Expression.Parameter(typeof(T), "value");
        var convertedInstance = Expression.Convert(instanceParameter, instanceType);
        Expression assignment = member switch
        {
            FieldInfo field => Expression.Assign(
                Expression.Field(convertedInstance, field),
                Expression.Convert(valueParameter, field.FieldType)),
            PropertyInfo prop => Expression.Call(
                convertedInstance,
                prop.SetMethod
                    ?? throw new ScriptInvocationException($"成员 {member.Name} 没有 setter"),
                Expression.Convert(valueParameter, prop.PropertyType)),
            _ => throw new ScriptInvocationException($"不支持的成员类型 {member.GetType().Name}: {member.Name}")
        };
        return Expression.Lambda<Action<object?, T>>(assignment, instanceParameter, valueParameter).Compile();
    }

    private static IOpenMemberGetter<T> CreateOpenGetter<T>(MethodInfo getMethod) =>
        (IOpenMemberGetter<T>)Activator.CreateInstance(
            typeof(OpenMemberGetter<,>).MakeGenericType(getMethod.DeclaringType!, typeof(T)),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null,
            [getMethod],
            null)!;

    private static IOpenMemberSetter<T> CreateOpenSetter<T>(MethodInfo setMethod) =>
        (IOpenMemberSetter<T>)Activator.CreateInstance(
            typeof(OpenMemberSetter<,>).MakeGenericType(setMethod.DeclaringType!, typeof(T)),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null,
            [setMethod],
            null)!;

    private interface IOpenMemberGetter<T>
    {
        T Get(object? instance);
    }

    private sealed class OpenMemberGetter<TI, T> : IOpenMemberGetter<T>
    {
        private readonly Func<TI, T> _method;

        public OpenMemberGetter(MethodInfo method)
        {
            _method = (Func<TI, T>)method.CreateDelegate(typeof(Func<TI, T>));
        }

        public T Get(object? instance) => _method((TI)instance!);
    }

    private interface IOpenMemberSetter<T>
    {
        void Set(object? instance, T value);
    }

    private sealed class OpenMemberSetter<TI, T> : IOpenMemberSetter<T>
    {
        private readonly Action<TI, T> _method;

        public OpenMemberSetter(MethodInfo method)
        {
            _method = (Action<TI, T>)method.CreateDelegate(typeof(Action<TI, T>));
        }

        public void Set(object? instance, T value) => _method((TI)instance!, value);
    }
}
