using System.Linq.Expressions;

namespace CSharpScript;

public static class TypesHelper
{
    public static Type VoidType => typeof(void);

    public static Type ActionType(params Type[] parameterTypes) =>
        parameterTypes.Length == 0 ? typeof(Action) : Expression.GetActionType(parameterTypes);

    public static Type FuncType(Type resultType, params Type[] parameterTypes) =>
        Expression.GetFuncType([.. parameterTypes, resultType]);
}
