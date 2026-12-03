namespace CSharpScript;

/// <summary>代理家族标识，作为唯一方法名缓存键的一部分。</summary>
public enum MethodKind : byte
{
    Action,
    Func,
    AsyncAction,
    AsyncFunc,
    Get,
    Set
}

/// <summary>
/// 实例侧唯一方法名缓存键：同一类型内 "方法名 + 家族" 即可唯一确定代理，无需拼接泛型形状。
/// 为值类型结构体，查表不产生堆分配。
/// </summary>
public readonly record struct MemberKey(string Name, MethodKind Kind);

/// <summary>
/// 静态侧唯一方法名缓存键："类型名 + 方法名 + 家族" 唯一确定代理，为结构体，查表不产生堆分配。
/// </summary>
internal readonly record struct StaticMethodKey(string TypeName, string MethodName, MethodKind Kind);

/// <summary>
/// 静态侧成员（公开字段/属性）唯一名缓存键："类型名 + 成员名 + 读写方向"。
/// 与 <see cref="StaticMethodKey"/> 结构同构但落在独立字典里，语义上区分方法代理与成员存取。
/// </summary>
internal readonly record struct StaticMemberKey(string TypeName, string MemberName, MethodKind Kind);
