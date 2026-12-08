using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace CSharpScript;

/// <summary>
/// 实例方法开放委托的类型级两层缓存，外层按实例类型 ConditionalWeakTable&lt;Type, ...&gt; 弱键分桶。
/// 第一层 UniqueCache 以 (方法名, 家族) 为键，只缓存方法名在该类型中唯一（重载数量为 1）的包装，
/// 这一层命中不需要拼接泛型形状字符串；第二层 ShapeCache 以含全部泛型形状的字符串为键，兜住重载。
/// Get* 只查缓存并返回 null（不触发反射），Create* 接收已查到的 MethodInfo 与重载数量：
/// 构建后写入形状层，重载数量为 1 时同时写入唯一层。
/// 调用方顺序为 Get(uniqueKey) → Get(cacheKey) → FindInstanceMethod + Create，热路径零分配零反射。
/// 脚本程序集为 collectible，类型回收后两个分桶随之释放，无需版本号失效机制。
/// </summary>
public static class ScriptObjectFuncHelper
{
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<MemberKey, object>> UniqueCache = new();

    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, object>> ShapeCache = new();

    // ---- Action ----

    public static IScriptObjectActionMethod? GetAction(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod? GetAction(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod>(instanceType, cacheKey);

    public static IScriptObjectActionMethod? CreateAction(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<>), []);

    public static IScriptObjectActionMethod<T1>? GetAction<T1>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1>? GetAction<T1>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1>? CreateAction<T1>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,>), [typeof(T1)]);

    public static IScriptObjectActionMethod<T1, T2>? GetAction<T1, T2>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1, T2>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1, T2>? GetAction<T1, T2>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1, T2>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2>? CreateAction<T1, T2>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,,>), [typeof(T1), typeof(T2)]);

    public static IScriptObjectActionMethod<T1, T2, T3>? GetAction<T1, T2, T3>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1, T2, T3>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1, T2, T3>? GetAction<T1, T2, T3>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1, T2, T3>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3>? CreateAction<T1, T2, T3>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,,,>), [typeof(T1), typeof(T2), typeof(T3)]);

    public static IScriptObjectActionMethod<T1, T2, T3, T4>? GetAction<T1, T2, T3, T4>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1, T2, T3, T4>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4>? GetAction<T1, T2, T3, T4>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1, T2, T3, T4>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4>? CreateAction<T1, T2, T3, T4>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3, T4>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5>? GetAction<T1, T2, T3, T4, T5>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1, T2, T3, T4, T5>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5>? GetAction<T1, T2, T3, T4, T5>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1, T2, T3, T4, T5>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5>? CreateAction<T1, T2, T3, T4, T5>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3, T4, T5>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>? GetAction<T1, T2, T3, T4, T5, T6>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>? GetAction<T1, T2, T3, T4, T5, T6>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>? CreateAction<T1, T2, T3, T4, T5, T6>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6)]);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>? GetAction<T1, T2, T3, T4, T5, T6, T7>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>? GetAction<T1, T2, T3, T4, T5, T6, T7>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>? CreateAction<T1, T2, T3, T4, T5, T6, T7>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7)]);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>? GetAction<T1, T2, T3, T4, T5, T6, T7, T8>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>? GetAction<T1, T2, T3, T4, T5, T6, T7, T8>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>? CreateAction<T1, T2, T3, T4, T5, T6, T7, T8>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8)]);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>? GetAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>? GetAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>? CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9)]);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>? GetAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(instanceType, uniqueKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>? GetAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(instanceType, cacheKey);

    public static IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>? CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenActionMethod<,,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10)]);

    // ---- Func ----

    public static IScriptObjectFuncMethod<TResult>? GetFunc<TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<TResult>? GetFunc<TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<TResult>? CreateFunc<TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,>), [typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, TResult>? GetFunc<T1, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, TResult>? GetFunc<T1, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, TResult>? CreateFunc<T1, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,>), [typeof(T1), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, TResult>? GetFunc<T1, T2, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, T2, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, T2, TResult>? GetFunc<T1, T2, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, T2, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, TResult>? CreateFunc<T1, T2, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,,>), [typeof(T1), typeof(T2), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, TResult>? GetFunc<T1, T2, T3, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, T2, T3, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, TResult>? GetFunc<T1, T2, T3, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, T2, T3, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, TResult>? CreateFunc<T1, T2, T3, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>? GetFunc<T1, T2, T3, T4, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>? GetFunc<T1, T2, T3, T4, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>? CreateFunc<T1, T2, T3, T4, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>? GetFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>? GetFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>? CreateFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>? CreateFunc<T1, T2, T3, T4, T5, T6, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>? CreateFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>? CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>? CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult)]);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>? GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>>(instanceType, cacheKey);

    public static IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>? CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenFuncMethod<,,,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult)]);

    // ---- AsyncAction ----

    public static IScriptObjectAsyncActionMethod? GetAsyncAction(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod? GetAsyncAction(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod? CreateAsyncAction(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<>), []);

    public static IScriptObjectAsyncActionMethod<T1>? GetAsyncAction<T1>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1>? GetAsyncAction<T1>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1>? CreateAsyncAction<T1>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,>), [typeof(T1)]);

    public static IScriptObjectAsyncActionMethod<T1, T2>? GetAsyncAction<T1, T2>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1, T2>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1, T2>? GetAsyncAction<T1, T2>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1, T2>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2>? CreateAsyncAction<T1, T2>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,,>), [typeof(T1), typeof(T2)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3>? GetAsyncAction<T1, T2, T3>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1, T2, T3>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3>? GetAsyncAction<T1, T2, T3>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1, T2, T3>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3>? CreateAsyncAction<T1, T2, T3>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,>), [typeof(T1), typeof(T2), typeof(T3)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4>? GetAsyncAction<T1, T2, T3, T4>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1, T2, T3, T4>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4>? GetAsyncAction<T1, T2, T3, T4>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1, T2, T3, T4>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4>? CreateAsyncAction<T1, T2, T3, T4>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3, T4>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>? GetAsyncAction<T1, T2, T3, T4, T5>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>? GetAsyncAction<T1, T2, T3, T4, T5>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>? CreateAsyncAction<T1, T2, T3, T4, T5>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>? GetAsyncAction<T1, T2, T3, T4, T5, T6>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>? GetAsyncAction<T1, T2, T3, T4, T5, T6>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>? CreateAsyncAction<T1, T2, T3, T4, T5, T6>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>? GetAsyncAction<T1, T2, T3, T4, T5, T6, T7>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>? GetAsyncAction<T1, T2, T3, T4, T5, T6, T7>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>? CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>? GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>? GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>? CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>? GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>? GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>? CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9)]);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>? GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>? GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(instanceType, cacheKey);

    public static IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>? CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncActionMethod<,,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10)]);

    // ---- AsyncFunc ----

    public static IScriptObjectAsyncFuncMethod<TResult>? GetAsyncFunc<TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<TResult>? GetAsyncFunc<TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<TResult>? CreateAsyncFunc<TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,>), [typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, TResult>? GetAsyncFunc<T1, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, TResult>? GetAsyncFunc<T1, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, TResult>? CreateAsyncFunc<T1, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,>), [typeof(T1), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, TResult>? GetAsyncFunc<T1, T2, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, T2, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, TResult>? GetAsyncFunc<T1, T2, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, T2, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, TResult>? CreateAsyncFunc<T1, T2, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,>), [typeof(T1), typeof(T2), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>? GetAsyncFunc<T1, T2, T3, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>? GetAsyncFunc<T1, T2, T3, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>? CreateAsyncFunc<T1, T2, T3, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>? GetAsyncFunc<T1, T2, T3, T4, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>? GetAsyncFunc<T1, T2, T3, T4, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>? CreateAsyncFunc<T1, T2, T3, T4, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>? CreateAsyncFunc<T1, T2, T3, T4, T5, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>? CreateAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>? CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>? CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>? CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult)]);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(Type instanceType, MemberKey uniqueKey) =>
        GetUnique<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>>(instanceType, uniqueKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>? GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(Type instanceType, string cacheKey) =>
        GetShape<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>>(instanceType, cacheKey);

    public static IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>? CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(Type instanceType, MemberKey uniqueKey, string cacheKey, int overloadCount, MethodInfo method) =>
        Create<IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>>(instanceType, uniqueKey, cacheKey, overloadCount, method, typeof(ScriptObjectOpenAsyncFuncMethod<,,,,,,,,,,,>), [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult)]);

    private static TInterface? GetUnique<TInterface>(Type instanceType, MemberKey uniqueKey)
        where TInterface : class =>
        UniqueCache.TryGetValue(instanceType, out var bucket) && bucket.TryGetValue(uniqueKey, out var wrapper)
            ? wrapper as TInterface
            : null;

    private static TInterface? GetShape<TInterface>(Type instanceType, string cacheKey)
        where TInterface : class =>
        ShapeCache.TryGetValue(instanceType, out var bucket) && bucket.TryGetValue(cacheKey, out var wrapper)
            ? wrapper as TInterface
            : null;

    /// <summary>
    /// 值类型实例无法创建开放实例委托（首参必须 byref），直接返回 null 由调用方回退闭包绑定，不写入类型级缓存。
    /// overloadCount 为 1 表示方法名在该类型中唯一，此时额外写入唯一层；否则只写形状层避免重载互相覆盖。
    /// </summary>
    private static TInterface? Create<TInterface>(
        Type instanceType,
        MemberKey uniqueKey,
        string cacheKey,
        int overloadCount,
        MethodInfo method,
        Type openDefinition,
        Type[] genericArgs)
        where TInterface : class
    {
        if (instanceType.IsValueType)
        {
            return null;
        }

        var shapeBucket = ShapeCache.GetValue(
            instanceType, static _ => new ConcurrentDictionary<string, object>(StringComparer.Ordinal));

        TInterface created;
        if (shapeBucket.TryGetValue(cacheKey, out var cached))
        {
            return (TInterface)cached;
        }
        else
        {
            created = (TInterface)Activator.CreateInstance(
                openDefinition.MakeGenericType([method.DeclaringType!, .. genericArgs]),
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                [method],
                null)!;
            if (!shapeBucket.TryAdd(cacheKey, created))
            {
                created = (TInterface)shapeBucket[cacheKey];
            }
        }

        if (overloadCount == 1)
        {
            var uniqueBucket = UniqueCache.GetValue(instanceType, static _ => new ConcurrentDictionary<MemberKey, object>());
            uniqueBucket.TryAdd(uniqueKey, created);
        }

        return created;
    }
}
