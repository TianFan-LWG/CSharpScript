using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace CSharpScript;

/// <summary>
/// 实例方法开放委托的静态缓存：外层按实例类型 ConditionalWeakTable&lt;Type, ...&gt; 弱键分桶，
/// 内层 ConcurrentDictionary&lt;string, object&gt; 以"方法名+泛型形状"为键。
/// Get* 只查缓存，未命中返回 null（不触发任何反射，也不接收查找委托）；
/// Create* 接收已查到的 MethodInfo，构建开放委托包装并写入缓存。
/// 调用方先 Get 判空，未命中才 FindInstanceMethod，再 Create，避免热路径分配查找闭包。
/// 脚本程序集为 collectible，类型回收后分桶随之释放，无需版本号失效机制。
/// cacheKey 必须包含方法名、家族类别与全部泛型参数类型，保证同键形状唯一。
/// </summary>
public static class ScriptObjectFuncHelper
{
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, object>> Cache = new();

    public static IScriptObjectActionMethod? GetAction(Type instanceType, string cacheKey) =>
        Get<IScriptObjectActionMethod>(instanceType, cacheKey);

    public static IScriptObjectActionMethod? CreateAction(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectActionMethod>(instanceType, cacheKey, method, typeof(ScriptObjectOpenActionMethod<>), []);

    public static IScriptObjectActionMethod<T1>? GetAction<T1>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectActionMethod<T1>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1>? CreateAction<T1>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenActionMethod<,>), [typeof(T1)]);

    public static IScriptObjectActionMethod<T1, T2>? GetAction<T1, T2>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectActionMethod<T1, T2>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2>? CreateAction<T1, T2>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenActionMethod<,,>), [typeof(T1), typeof(T2)]);

    public static IScriptObjectActionMethod<T1, T2, T3>? GetAction<T1, T2, T3>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectActionMethod<T1, T2, T3>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3>? CreateAction<T1, T2, T3>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenActionMethod<,,,>), [typeof(T1), typeof(T2), typeof(T3)]);

    public static IScriptObjectActionMethod<T1, T2, T3, T4>? GetAction<T1, T2, T3, T4>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectActionMethod<T1, T2, T3, T4>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4>? CreateAction<T1, T2, T3, T4>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3, T4>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenActionMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5>? GetAction<T1, T2, T3, T4, T5>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectActionMethod<T1, T2, T3, T4, T5>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5>? CreateAction<T1, T2, T3, T4, T5>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3, T4, T5>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenActionMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);

    public static IScriptObjectFuncMethod<TResult>? GetFunc<TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectFuncMethod<TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<TResult>? CreateFunc<TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenFuncMethod<,>), [typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, TResult>? GetFunc<T1, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectFuncMethod<T1, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, TResult>? CreateFunc<T1, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenFuncMethod<,,>), [typeof(T1), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, TResult>? GetFunc<T1, T2, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectFuncMethod<T1, T2, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, TResult>? CreateFunc<T1, T2, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenFuncMethod<,,,>), [typeof(T1), typeof(T2), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, TResult>? GetFunc<T1, T2, T3, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectFuncMethod<T1, T2, T3, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, TResult>? CreateFunc<T1, T2, T3, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenFuncMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>? GetFunc<T1, T2, T3, T4, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>? CreateFunc<T1, T2, T3, T4, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenFuncMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>? GetFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>? CreateFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenFuncMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult)]);

    public static IScriptObjectAsyncActionMethod? GetAsyncAction(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncActionMethod>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod? CreateAsyncAction(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncActionMethod<>), []);

    public static IScriptObjectAsyncActionMethod<T1>? GetAsyncAction<T1>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncActionMethod<T1>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1>? CreateAsyncAction<T1>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncActionMethod<,>), [typeof(T1)]);

    public static IScriptObjectAsyncActionMethod<T1, T2>? GetAsyncAction<T1, T2>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncActionMethod<T1, T2>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2>? CreateAsyncAction<T1, T2>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncActionMethod<,,>), [typeof(T1), typeof(T2)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3>? GetAsyncAction<T1, T2, T3>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncActionMethod<T1, T2, T3>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3>? CreateAsyncAction<T1, T2, T3>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,>), [typeof(T1), typeof(T2), typeof(T3)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4>? GetAsyncAction<T1, T2, T3, T4>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncActionMethod<T1, T2, T3, T4>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4>? CreateAsyncAction<T1, T2, T3, T4>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3, T4>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>? GetAsyncAction<T1, T2, T3, T4, T5>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>? CreateAsyncAction<T1, T2, T3, T4, T5>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);

    public static IScriptObjectAsyncFuncMethod<TResult>? GetAsyncFunc<TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncFuncMethod<TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<TResult>? CreateAsyncFunc<TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncFuncMethod<,>), [typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, TResult>? GetAsyncFunc<T1, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncFuncMethod<T1, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, TResult>? CreateAsyncFunc<T1, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,>), [typeof(T1), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, TResult>? GetAsyncFunc<T1, T2, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncFuncMethod<T1, T2, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, TResult>? CreateAsyncFunc<T1, T2, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,>), [typeof(T1), typeof(T2), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>? GetAsyncFunc<T1, T2, T3, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>? CreateAsyncFunc<T1, T2, T3, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>? GetAsyncFunc<T1, T2, T3, T4, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>? CreateAsyncFunc<T1, T2, T3, T4, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, string cacheKey) =>
        Get<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>? CreateAsyncFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, string cacheKey, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, cacheKey, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult)]);

    private static TInterface? Get<TInterface>(Type instanceType, string cacheKey)
        where TInterface : class =>
        Cache.TryGetValue(instanceType, out var bucket) && bucket.TryGetValue(cacheKey, out var wrapper)
            ? wrapper as TInterface
            : null;

    /// <summary>
    /// 值类型实例无法创建开放实例委托（首参必须 byref），直接返回 null 由调用方回退闭包绑定，
    /// 不写入类型级缓存。cacheKey 含全部泛型形状，同键不会出现形态冲突。
    /// </summary>
    private static TInterface? Create<TInterface>(Type instanceType, string cacheKey, MethodInfo method, Type openDefinition, Type[] genericArgs)
        where TInterface : class
    {
        if (instanceType.IsValueType)
        {
            return null;
        }

        var bucket = Cache.GetValue(instanceType, static _ => new ConcurrentDictionary<string, object>(StringComparer.Ordinal));
        return bucket.GetOrAdd(cacheKey, _ => Activator.CreateInstance(
            openDefinition.MakeGenericType([method.DeclaringType!, .. genericArgs]),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null,
            [method],
            null)!) as TInterface;
    }
}
