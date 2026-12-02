using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace CSharpScript;

/// <summary>
/// 实例方法开放委托的静态缓存：外层按实例类型 ConditionalWeakTable&lt;Type, ...&gt; 弱键分桶，
/// 内层 ConcurrentDictionary&lt;string, object&gt; 以"方法名+泛型形状"为键。
/// 命中时直接返回开放委托包装，跳过 FindInstanceMethod 反射查找；未命中才回调查找 MethodInfo 并构建。
/// 脚本程序集为 collectible，类型回收后分桶随之释放，无需版本号失效机制。
/// cacheKey 必须包含方法名、家族类别与全部泛型参数类型，保证同键形状唯一。
/// </summary>
public static class ScriptObjectFuncHelper
{
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, object>> Cache = new();

    public static IScriptObjectActionMethod? GetOrCreateAction(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectActionMethod>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenActionMethod<>), []) as IScriptObjectActionMethod;

    public static IScriptObjectActionMethod<T1>? GetOrCreateAction<T1>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectActionMethod<T1>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenActionMethod<,>), [typeof(T1)]) as IScriptObjectActionMethod<T1>;

    public static IScriptObjectActionMethod<T1, T2>? GetOrCreateAction<T1, T2>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectActionMethod<T1, T2>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenActionMethod<,,>), [typeof(T1), typeof(T2)]) as IScriptObjectActionMethod<T1, T2>;

    public static IScriptObjectActionMethod<T1, T2, T3>? GetOrCreateAction<T1, T2, T3>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectActionMethod<T1, T2, T3>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenActionMethod<,,,>), [typeof(T1), typeof(T2), typeof(T3)]) as IScriptObjectActionMethod<T1, T2, T3>;

    public static IScriptObjectActionMethod<T1, T2, T3, T4>? GetOrCreateAction<T1, T2, T3, T4>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectActionMethod<T1, T2, T3, T4>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenActionMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]) as IScriptObjectActionMethod<T1, T2, T3, T4>;

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5>? GetOrCreateAction<T1, T2, T3, T4, T5>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectActionMethod<T1, T2, T3, T4, T5>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenActionMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]) as IScriptObjectActionMethod<T1, T2, T3, T4, T5>;

    public static IScriptObjectFuncMethod<TResult>? GetOrCreateFunc<TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectFuncMethod<TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenFuncMethod<,>), [typeof(TResult)]) as IScriptObjectFuncMethod<TResult>;

    public static IScriptObjectFuncMethod<T1, TResult>? GetOrCreateFunc<T1, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectFuncMethod<T1, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenFuncMethod<,,>), [typeof(T1), typeof(TResult)]) as IScriptObjectFuncMethod<T1, TResult>;

    public static IScriptObjectFuncMethod<T1, T2, TResult>? GetOrCreateFunc<T1, T2, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectFuncMethod<T1, T2, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenFuncMethod<,,,>), [typeof(T1), typeof(T2), typeof(TResult)]) as IScriptObjectFuncMethod<T1, T2, TResult>;

    public static IScriptObjectFuncMethod<T1, T2, T3, TResult>? GetOrCreateFunc<T1, T2, T3, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectFuncMethod<T1, T2, T3, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenFuncMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(TResult)]) as IScriptObjectFuncMethod<T1, T2, T3, TResult>;

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>? GetOrCreateFunc<T1, T2, T3, T4, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenFuncMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult)]) as IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>;

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>? GetOrCreateFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenFuncMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult)]) as IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>;

    public static IScriptObjectAsyncActionMethod? GetOrCreateAsyncAction(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncActionMethod>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncActionMethod<>), []) as IScriptObjectAsyncActionMethod;

    public static IScriptObjectAsyncActionMethod<T1>? GetOrCreateAsyncAction<T1>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncActionMethod<T1>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncActionMethod<,>), [typeof(T1)]) as IScriptObjectAsyncActionMethod<T1>;

    public static IScriptObjectAsyncActionMethod<T1, T2>? GetOrCreateAsyncAction<T1, T2>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncActionMethod<T1, T2>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncActionMethod<,,>), [typeof(T1), typeof(T2)]) as IScriptObjectAsyncActionMethod<T1, T2>;

    public static IScriptObjectAsyncActionMethod<T1, T2, T3>? GetOrCreateAsyncAction<T1, T2, T3>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncActionMethod<T1, T2, T3>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncActionMethod<,,,>), [typeof(T1), typeof(T2), typeof(T3)]) as IScriptObjectAsyncActionMethod<T1, T2, T3>;

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4>? GetOrCreateAsyncAction<T1, T2, T3, T4>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncActionMethod<T1, T2, T3, T4>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncActionMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]) as IScriptObjectAsyncActionMethod<T1, T2, T3, T4>;

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>? GetOrCreateAsyncAction<T1, T2, T3, T4, T5>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncActionMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]) as IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>;

    public static IScriptObjectAsyncFuncMethod<TResult>? GetOrCreateAsyncFunc<TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncFuncMethod<TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncFuncMethod<,>), [typeof(TResult)]) as IScriptObjectAsyncFuncMethod<TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, TResult>? GetOrCreateAsyncFunc<T1, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncFuncMethod<T1, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncFuncMethod<,,>), [typeof(T1), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, T2, TResult>? GetOrCreateAsyncFunc<T1, T2, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncFuncMethod<T1, T2, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncFuncMethod<,,,>), [typeof(T1), typeof(T2), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, T2, TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>? GetOrCreateAsyncFunc<T1, T2, T3, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>? GetOrCreateAsyncFunc<T1, T2, T3, T4, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>;

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>? GetOrCreateAsyncFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod) =>
        GetOrCreate<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, cacheKey, findMethod, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult)]) as IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>;

    /// <summary>
    /// 值类型实例无法创建开放实例委托（首参必须 byref），直接返回 null 由调用方回退闭包绑定，
    /// 不触发 findMethod 反射查找。cacheKey 含全部泛型形状，同键不会出现形态冲突。
    /// </summary>
    private static object? GetOrCreate<TInterface>(Type instanceType, string cacheKey, Func<MethodInfo> findMethod, Type openDefinition, Type[] genericArgs)
        where TInterface : class
    {
        if (instanceType.IsValueType)
        {
            return null;
        }

        var bucket = Cache.GetValue(instanceType, static t => new ConcurrentDictionary<string, object>(StringComparer.Ordinal));
        return bucket.GetOrAdd(cacheKey, _ =>
        {
            var method = findMethod();
            return Activator.CreateInstance(
                openDefinition.MakeGenericType([method.DeclaringType!, .. genericArgs]),
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                [method],
                null)!;
        });
    }
}
