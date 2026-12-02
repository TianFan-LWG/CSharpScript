using System.Reflection;
using System.Runtime.CompilerServices;

namespace CSharpScript;

/// <summary>
/// 实例方法开放委托（非闭包）的静态缓存。
/// 以 MethodInfo 为弱键存入 ConditionalWeakTable：脚本程序集为 collectible，
/// 重载产生的是全新类型与 MethodInfo，天然不串版本；脚本卸载且外部引用断开后，
/// 缓存条目随程序集一起被回收，无需版本号失效机制。
/// </summary>
public static class ScriptObjectFuncHelper
{
    private static readonly ConditionalWeakTable<MethodInfo, object> Cache = new();

    public static IScriptObjectActionMethod? GetOrCreateAction(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectActionMethod), typeof(ScriptObjectOpenActionMethod<>), []) as IScriptObjectActionMethod;

    public static IScriptObjectActionMethod<T1>? GetOrCreateAction<T1>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectActionMethod<T1>), typeof(ScriptObjectOpenActionMethod<,>), [typeof(T1)]) as IScriptObjectActionMethod<T1>;

    public static IScriptObjectActionMethod<T1, T2>? GetOrCreateAction<T1, T2>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectActionMethod<T1, T2>), typeof(ScriptObjectOpenActionMethod<,,>), [typeof(T1), typeof(T2)]) as IScriptObjectActionMethod<T1, T2>;

    public static IScriptObjectActionMethod<T1, T2, T3>? GetOrCreateAction<T1, T2, T3>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectActionMethod<T1, T2, T3>), typeof(ScriptObjectOpenActionMethod<,,,>), [typeof(T1), typeof(T2), typeof(T3)]) as IScriptObjectActionMethod<T1, T2, T3>;

    public static IScriptObjectActionMethod<T1, T2, T3, T4>? GetOrCreateAction<T1, T2, T3, T4>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectActionMethod<T1, T2, T3, T4>), typeof(ScriptObjectOpenActionMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]) as IScriptObjectActionMethod<T1, T2, T3, T4>;

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5>? GetOrCreateAction<T1, T2, T3, T4, T5>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectActionMethod<T1, T2, T3, T4, T5>), typeof(ScriptObjectOpenActionMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]) as IScriptObjectActionMethod<T1, T2, T3, T4, T5>;

    public static IScriptObjectFuncMethod<TResult>? GetOrCreateFunc<TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectFuncMethod<TResult>), typeof(ScriptObjectOpenFuncMethod<,>), [typeof(TResult)]) as IScriptObjectFuncMethod<TResult>;

    public static IScriptObjectFuncMethod<T1, TResult>? GetOrCreateFunc<T1, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectFuncMethod<T1, TResult>), typeof(ScriptObjectOpenFuncMethod<,,>), [typeof(T1), typeof(TResult)]) as IScriptObjectFuncMethod<T1, TResult>;

    public static IScriptObjectFuncMethod<T1, T2, TResult>? GetOrCreateFunc<T1, T2, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectFuncMethod<T1, T2, TResult>), typeof(ScriptObjectOpenFuncMethod<,,,>), [typeof(T1), typeof(T2), typeof(TResult)]) as IScriptObjectFuncMethod<T1, T2, TResult>;

    public static IScriptObjectFuncMethod<T1, T2, T3, TResult>? GetOrCreateFunc<T1, T2, T3, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectFuncMethod<T1, T2, T3, TResult>), typeof(ScriptObjectOpenFuncMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(TResult)]) as IScriptObjectFuncMethod<T1, T2, T3, TResult>;

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>? GetOrCreateFunc<T1, T2, T3, T4, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>), typeof(ScriptObjectOpenFuncMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult)]) as IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>;

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>? GetOrCreateFunc<T1, T2, T3, T4, T5, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>), typeof(ScriptObjectOpenFuncMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult)]) as IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>;

    public static IScriptObjectAsyncActionMethod? GetOrCreateAsyncAction(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncActionMethod), typeof(ScriptObjectOpenAsyncActionMethod<>), []) as IScriptObjectAsyncActionMethod;

    public static IScriptObjectAsyncActionMethod<T1>? GetOrCreateAsyncAction<T1>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncActionMethod<T1>), typeof(ScriptObjectOpenAsyncActionMethod<,>), [typeof(T1)]) as IScriptObjectAsyncActionMethod<T1>;

    public static IScriptObjectAsyncActionMethod<T1, T2>? GetOrCreateAsyncAction<T1, T2>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncActionMethod<T1, T2>), typeof(ScriptObjectOpenAsyncActionMethod<,,>), [typeof(T1), typeof(T2)]) as IScriptObjectAsyncActionMethod<T1, T2>;

    public static IScriptObjectAsyncActionMethod<T1, T2, T3>? GetOrCreateAsyncAction<T1, T2, T3>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncActionMethod<T1, T2, T3>), typeof(ScriptObjectOpenAsyncActionMethod<,,,>), [typeof(T1), typeof(T2), typeof(T3)]) as IScriptObjectAsyncActionMethod<T1, T2, T3>;

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4>? GetOrCreateAsyncAction<T1, T2, T3, T4>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncActionMethod<T1, T2, T3, T4>), typeof(ScriptObjectOpenAsyncActionMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]) as IScriptObjectAsyncActionMethod<T1, T2, T3, T4>;

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>? GetOrCreateAsyncAction<T1, T2, T3, T4, T5>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>), typeof(ScriptObjectOpenAsyncActionMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]) as IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>;

    public static IScriptObjectAsyncFuncMethod<TResult>? GetOrCreateAsyncFunc<TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncFuncMethod<TResult>), typeof(ScriptObjectOpenAsyncFuncMethod<,>), [typeof(TResult)]) as IScriptObjectAsyncFuncMethod<TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, TResult>? GetOrCreateAsyncFunc<T1, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncFuncMethod<T1, TResult>), typeof(ScriptObjectOpenAsyncFuncMethod<,,>), [typeof(T1), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, T2, TResult>? GetOrCreateAsyncFunc<T1, T2, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncFuncMethod<T1, T2, TResult>), typeof(ScriptObjectOpenAsyncFuncMethod<,,,>), [typeof(T1), typeof(T2), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, T2, TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>? GetOrCreateAsyncFunc<T1, T2, T3, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>), typeof(ScriptObjectOpenAsyncFuncMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>? GetOrCreateAsyncFunc<T1, T2, T3, T4, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>), typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>? GetOrCreateAsyncFunc<T1, T2, T3, T4, T5, TResult>(MethodInfo method) =>
        GetOrCreate(method, typeof(IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>), typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>;

    /// <summary>
    /// 开放实例委托的首参只能是方法声明类型（引用类型），值类型要求首参 byref 无法直接创建，
    /// 此时返回 null，由调用方回退到闭包绑定路径。
    /// 同一 MethodInfo 理论上可能匹配多个泛型形态（参数逆变），仅缓存首个命中的形态。
    /// </summary>
    private static object? GetOrCreate(MethodInfo method, Type interfaceType, Type openDefinition, Type[] genericArgs)
    {
        if (method.DeclaringType is not { } declaringType || declaringType.IsValueType)
        {
            return null;
        }

        if (Cache.TryGetValue(method, out var cached) && interfaceType.IsInstanceOfType(cached))
        {
            return cached;
        }

        var created = Activator.CreateInstance(
            openDefinition.MakeGenericType([declaringType, .. genericArgs]),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null,
            [method],
            null)!;

        Cache.AddOrUpdate(method, created);
        return created;
    }
}
