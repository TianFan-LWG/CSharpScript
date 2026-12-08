using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using CSharpScript.Exceptions;

namespace CSharpScript;

/// <summary>
/// 脚本成员强类型读写委托的构建与静态缓存：
/// 外层按实例类型 ConditionalWeakTable&lt;Type, ...&gt; 弱键分桶，内层以"成员名+方向+泛型形状"为键。
/// Get* 只查缓存，未命中返回 null（不做反射、不接收查找委托）；
/// Create* 接收已查到的 MemberInfo，构建读写委托并写入缓存。
/// 调用方先 Get 判空，未命中才 FindMember，再 Create，避免热路径分配查找闭包。
/// 开放委托包装与表达式树包装均按实例参数化，可跨实例共享；
/// 值类型实例的闭包绑定（setter 改箱子字段）不可共享，Create 时直接构建、不写入类型级缓存。
/// 静态成员另有两组同构缓存与构建入口（GetStatic*/CreateStatic*）：读写成 Func&lt;T&gt; 与 Action&lt;T&gt;，
/// 没有实例参数，因此不存在值类型闭包回退。
/// cacheKey 必须包含成员名、方向与泛型参数类型，保证同键构建结果唯一。
/// </summary>
internal static class MemberAccessor
{
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, object>> GetterCache = new();
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, object>> SetterCache = new();
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, object>> StaticGetterCache = new();
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, object>> StaticSetterCache = new();

    public static Func<object?, T>? GetGetter<T>(Type instanceType, string cacheKey) =>
        GetterCache.TryGetValue(instanceType, out var bucket) && bucket.TryGetValue(cacheKey, out var accessor)
            ? accessor as Func<object?, T>
            : null;

    public static Func<object?, T> CreateGetter<T>(Type instanceType, string cacheKey, MemberInfo member, object instance)
    {
        if (instanceType.IsValueType)
        {
            return BuildGetter<T>(member, instanceType, instance);
        }

        var bucket = GetterCache.GetValue(instanceType, static _ => new ConcurrentDictionary<string, object>(StringComparer.Ordinal));
        if (bucket.TryGetValue(cacheKey, out var cached))
        {
            return (Func<object?, T>)cached;
        }

        var getter = BuildGetter<T>(member, instanceType, instance);
        return bucket.TryAdd(cacheKey, getter) ? getter : (Func<object?, T>)bucket[cacheKey];
    }

    public static Action<object?, T>? GetSetter<T>(Type instanceType, string cacheKey) =>
        SetterCache.TryGetValue(instanceType, out var bucket) && bucket.TryGetValue(cacheKey, out var accessor)
            ? accessor as Action<object?, T>
            : null;

    public static Action<object?, T> CreateSetter<T>(Type instanceType, string cacheKey, MemberInfo member, object instance)
    {
        if (instanceType.IsValueType)
        {
            return BuildSetter<T>(member, instanceType, instance);
        }

        var bucket = SetterCache.GetValue(instanceType, static _ => new ConcurrentDictionary<string, object>(StringComparer.Ordinal));
        if (bucket.TryGetValue(cacheKey, out var cached))
        {
            return (Action<object?, T>)cached;
        }

        var setter = BuildSetter<T>(member, instanceType, instance);
        return bucket.TryAdd(cacheKey, setter) ? setter : (Action<object?, T>)bucket[cacheKey];
    }

    public static Func<T>? GetStaticGetter<T>(Type declaringType, string cacheKey) =>
        StaticGetterCache.TryGetValue(declaringType, out var bucket) && bucket.TryGetValue(cacheKey, out var accessor)
            ? accessor as Func<T>
            : null;

    public static Func<T> CreateStaticGetter<T>(Type declaringType, string cacheKey, MemberInfo member)
    {
        var bucket = StaticGetterCache.GetValue(declaringType, static _ => new ConcurrentDictionary<string, object>(StringComparer.Ordinal));
        if (bucket.TryGetValue(cacheKey, out var cached))
        {
            return (Func<T>)cached;
        }

        var getter = BuildStaticGetter<T>(member);
        return bucket.TryAdd(cacheKey, getter) ? getter : (Func<T>)bucket[cacheKey];
    }

    public static Action<T>? GetStaticSetter<T>(Type declaringType, string cacheKey) =>
        StaticSetterCache.TryGetValue(declaringType, out var bucket) && bucket.TryGetValue(cacheKey, out var accessor)
            ? accessor as Action<T>
            : null;

    public static Action<T> CreateStaticSetter<T>(Type declaringType, string cacheKey, MemberInfo member)
    {
        var bucket = StaticSetterCache.GetValue(declaringType, static _ => new ConcurrentDictionary<string, object>(StringComparer.Ordinal));
        if (bucket.TryGetValue(cacheKey, out var cached))
        {
            return (Action<T>)cached;
        }

        var setter = BuildStaticSetter<T>(member);
        return bucket.TryAdd(cacheKey, setter) ? setter : (Action<T>)bucket[cacheKey];
    }

    private static Func<T> BuildStaticGetter<T>(MemberInfo member)
    {
        if (member is PropertyInfo property && typeof(T) == property.PropertyType)
        {
            var getMethod = property.GetMethod
                ?? throw new ScriptInvocationException($"成员 {member.Name} 没有 getter");
            return (Func<T>)getMethod.CreateDelegate(typeof(Func<T>));
        }

        var body = Expression.Convert(Expression.MakeMemberAccess(null, member), typeof(T));
        return Expression.Lambda<Func<T>>(body).Compile();
    }

    private static Action<T> BuildStaticSetter<T>(MemberInfo member)
    {
        if (member is PropertyInfo property && typeof(T) == property.PropertyType)
        {
            var setMethod = property.SetMethod
                ?? throw new ScriptInvocationException($"成员 {member.Name} 没有 setter");
            return (Action<T>)setMethod.CreateDelegate(typeof(Action<T>));
        }

        var valueParameter = Expression.Parameter(typeof(T), "value");
        Expression assignment = member switch
        {
            FieldInfo field => Expression.Assign(
                Expression.Field(null, field),
                Expression.Convert(valueParameter, field.FieldType)),
            PropertyInfo prop => Expression.Call(
                prop.SetMethod
                    ?? throw new ScriptInvocationException($"成员 {member.Name} 没有 setter"),
                Expression.Convert(valueParameter, prop.PropertyType)),
            _ => throw new ScriptInvocationException($"不支持的成员类型 {member.GetType().Name}: {member.Name}")
        };
        return Expression.Lambda<Action<T>>(assignment, valueParameter).Compile();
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
