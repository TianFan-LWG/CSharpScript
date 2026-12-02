using System.Linq.Expressions;
using System.Reflection;
using CSharpScript.Exceptions;

namespace CSharpScript;

internal static class MemberAccessor
{
    public static Func<object?, T> CreateGetter<T>(MemberInfo member, Type instanceType, object instance)
    {
        if (member is PropertyInfo property && typeof(T) == property.PropertyType)
        {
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
}
