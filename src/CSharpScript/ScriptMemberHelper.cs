namespace CSharpScript;

/// <summary>
/// 静态公开字段与属性的强类型读写入口（CompiledScript 扩展），与实例成员同构：
/// 先在 CompiledScript 上查唯一层（类型名 + 成员名 + 方向，命中即直接调用），
/// 再查形状层（再加泛型形状），未命中才查 <see cref="MemberAccessor"/> 按声明类型分桶的类型级缓存，
/// 仍未命中才 FindStaticMember 并构建委托写回上面两层。
/// 静态成员没有实例参数，读写委托固定为 Func&lt;T&gt; 与 Action&lt;T&gt;，不存在值类型闭包回退。
/// </summary>
public static class ScriptMemberHelper
{
    extension(CompiledScript self)
    {
        #region Get

        public object? GetStatic(string typeName, string memberName) =>
            self.GetStatic<object?>(typeName, memberName);

        public T GetStatic<T>(string typeName, string memberName)
        {
            self.ThrowIfDisposed();
            var uniqueKey = new StaticMemberKey(typeName, memberName, MethodKind.Get);
            if (self.StaticUniqueMembers.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is Func<T> uniqueGetter)
            {
                return uniqueGetter();
            }

            var key = CacheKey(typeName, memberName, "get", typeof(T));
            if (self.StaticMembers.TryGetValue(key, out var cached) && cached is Func<T> getter)
            {
                return getter();
            }

            var declaringType = self.ResolveType(typeName);
            getter = MemberAccessor.GetStaticGetter<T>(declaringType, key)
                ?? MemberAccessor.CreateStaticGetter<T>(declaringType, key,
                    CompiledScript.FindStaticMember(declaringType, memberName, writable: false));
            self.StaticMembers[key] = getter;
            self.StaticUniqueMembers[uniqueKey] = getter;
            return getter();
        }

        public object? GetStatic(string qualifiedName)
        {
            var (typeName, memberName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.GetStatic(typeName, memberName);
        }

        public T GetStatic<T>(string qualifiedName)
        {
            var (typeName, memberName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.GetStatic<T>(typeName, memberName);
        }

        #endregion Get

        #region Set

        public void SetStatic(string typeName, string memberName, object? value) =>
            self.SetStatic<object?>(typeName, memberName, value);

        public void SetStatic<T>(string typeName, string memberName, T value)
        {
            self.ThrowIfDisposed();
            var uniqueKey = new StaticMemberKey(typeName, memberName, MethodKind.Set);
            if (self.StaticUniqueMembers.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is Action<T> uniqueSetter)
            {
                uniqueSetter(value);
                return;
            }

            var key = CacheKey(typeName, memberName, "set", typeof(T));
            if (self.StaticMembers.TryGetValue(key, out var cached) && cached is Action<T> setter)
            {
                setter(value);
                return;
            }

            var declaringType = self.ResolveType(typeName);
            setter = MemberAccessor.GetStaticSetter<T>(declaringType, key)
                ?? MemberAccessor.CreateStaticSetter<T>(declaringType, key,
                    CompiledScript.FindStaticMember(declaringType, memberName, writable: true));
            self.StaticMembers[key] = setter;
            self.StaticUniqueMembers[uniqueKey] = setter;
            setter(value);
        }

        public void SetStatic(string qualifiedName, object? value)
        {
            var (typeName, memberName) = CompiledScript.SplitQualifiedName(qualifiedName);
            self.SetStatic(typeName, memberName, value);
        }

        public void SetStatic<T>(string qualifiedName, T value)
        {
            var (typeName, memberName) = CompiledScript.SplitQualifiedName(qualifiedName);
            self.SetStatic(typeName, memberName, value);
        }

        #endregion Set
    }

    /// <summary>
    /// 完整缓存键必须含类型名、成员名、方向与泛型参数类型：同一个成员用不同 T 读取会得到不同的委托，
    /// 而不同脚本类型可能声明同名静态成员。
    /// </summary>
    private static string CacheKey(string typeName, string memberName, string kind, Type type) =>
        $"{typeName}.{memberName}:{kind}:{type.FullName}";
}
