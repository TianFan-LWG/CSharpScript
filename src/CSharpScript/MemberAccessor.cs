using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using CSharpScript.Exceptions;

namespace CSharpScript;

internal static class MemberAccessor
{
    private static readonly ConditionalWeakTable<MethodInfo, object> GetterCache = new();
    private static readonly ConditionalWeakTable<MethodInfo, object> SetterCache = new();

    public static Func<object?, T> CreateGetter<T>(MemberInfo member, Type instanceType, object instance)
    {
        if (member is PropertyInfo property && typeof(T) == property.PropertyType)
        {
            var open = GetOrCreateGetter<T>(property);
            if (open is not null)
            {
                return open.Get;
            }

            var getMethod = property.GetMethod
                ?? throw new ScriptInvocationException($"成员 {member.Name} 没有 getter");
            var bound = (Func<T>)getMethod.CreateDelegate(typeof(Func<T>), instance);
            return _ => bound();
        }

        var instanceParameter = Expression.Parameter(typeof(object), "instance");
        var body = Expression.Convert(
            Expression.MakeMemberAccess(Expression.Convert(instanceParameter, instanceType), member),
            typeof(T));
        return Expression.Lambda<Func<object?, T>>(body, instanceParameter).Compile();
    }

    public static Action<object?, T> CreateSetter<T>(MemberInfo member, Type instanceType, object instance)
    {
        if (member is PropertyInfo property && typeof(T) == property.PropertyType)
        {
            var open = GetOrCreateSetter<T>(property);
            if (open is not null)
            {
                return open.Set;
            }

            var setMethod = property.SetMethod
                ?? throw new ScriptInvocationException($"成员 {member.Name} 没有 setter");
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

    /// <summary>
    /// 属性 getter 开放委托（Func&lt;TI, T&gt;，TI 为声明类型）按 getMethod 静态缓存。
    /// 缓存命中条件要求 typeof(T) == PropertyType，同一 getMethod 只对应一种 T，无泛型形态冲突。
    /// </summary>
    private static IOpenMemberGetter<T>? GetOrCreateGetter<T>(PropertyInfo property)
    {
        var getMethod = property.GetMethod;
        if (getMethod?.DeclaringType is not { } declaringType || declaringType.IsValueType)
        {
            return null;
        }

        return (IOpenMemberGetter<T>)GetterCache.GetValue(getMethod, m =>
            Activator.CreateInstance(
                typeof(OpenMemberGetter<,>).MakeGenericType(m.DeclaringType!, typeof(T)),
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                [m],
                null)!);
    }

    /// <summary>属性 setter 开放委托（Action&lt;TI, T&gt;）按 setMethod 静态缓存。</summary>
    private static IOpenMemberSetter<T>? GetOrCreateSetter<T>(PropertyInfo property)
    {
        var setMethod = property.SetMethod;
        if (setMethod?.DeclaringType is not { } declaringType || declaringType.IsValueType)
        {
            return null;
        }

        return (IOpenMemberSetter<T>)SetterCache.GetValue(setMethod, m =>
            Activator.CreateInstance(
                typeof(OpenMemberSetter<,>).MakeGenericType(m.DeclaringType!, typeof(T)),
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                [m],
                null)!);
    }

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
