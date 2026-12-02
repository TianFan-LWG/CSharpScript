using System.Linq.Expressions;
using System.Reflection;
using CSharpScript.Exceptions;

namespace CSharpScript;

internal static class MemberAccessor
{
    public static Func<object?, T> CreateGetter<T>(MemberInfo member, Type instanceType)
    {
        var instance = Expression.Parameter(typeof(object), "instance");
        var body = Expression.Convert(
            Expression.MakeMemberAccess(Expression.Convert(instance, instanceType), member),
            typeof(T));
        return Expression.Lambda<Func<object?, T>>(body, instance).Compile();
    }

    public static Action<object?, T> CreateSetter<T>(MemberInfo member, Type instanceType)
    {
        var instance = Expression.Parameter(typeof(object), "instance");
        var value = Expression.Parameter(typeof(T), "value");
        var convertedInstance = Expression.Convert(instance, instanceType);
        Expression assignment = member switch
        {
            FieldInfo field => Expression.Assign(
                Expression.Field(convertedInstance, field),
                Expression.Convert(value, field.FieldType)),
            PropertyInfo property => Expression.Call(
                convertedInstance,
                property.SetMethod
                    ?? throw new ScriptInvocationException($"成员 {member.Name} 没有 setter"),
                Expression.Convert(value, property.PropertyType)),
            _ => throw new ScriptInvocationException($"不支持的成员类型 {member.GetType().Name}: {member.Name}")
        };
        return Expression.Lambda<Action<object?, T>>(assignment, instance, value).Compile();
    }
}
