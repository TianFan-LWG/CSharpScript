namespace CSharpScript;

/// <summary>
/// 静态方法强类型代理的构建缓存与调用入口（CompiledScript 扩展）：
/// 代理按 (类型名, 方法名, 家族, 全部泛型形状) 缓存在 CompiledScript 上，命中直接返回同一代理实例，
/// 只有首个调用才 FindStaticMethod + CreateDelegate，此后调用只剩字典查找与委托调用。
/// 缓存随 CompiledScript.Dispose 清空，代理不再钉住 collectible 程序集。
/// </summary>
public static class ScriptFuncHelper
{
    extension(CompiledScript self)
    {
        #region CreateMethod

        // action
        public ScriptActionMethod CreateActionMethod(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName);
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 0);
            var created = new ScriptActionMethod(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod CreateActionMethod(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateActionMethod(typeName, methodName);
        }

        public ScriptActionMethod<T1> CreateActionMethod<T1>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]);
            var created = new ScriptActionMethod<T1>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1> CreateActionMethod<T1>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateActionMethod<T1>(typeName, methodName);
        }

        public ScriptActionMethod<T1, T2> CreateActionMethod<T1, T2>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1, T2> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1), typeof(T2));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1, T2>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]);
            var created = new ScriptActionMethod<T1, T2>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1, T2> CreateActionMethod<T1, T2>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateActionMethod<T1, T2>(typeName, methodName);
        }

        public ScriptActionMethod<T1, T2, T3> CreateActionMethod<T1, T2, T3>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1, T2, T3> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1, T2, T3>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            var created = new ScriptActionMethod<T1, T2, T3>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1, T2, T3> CreateActionMethod<T1, T2, T3>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateActionMethod<T1, T2, T3>(typeName, methodName);
        }

        public ScriptActionMethod<T1, T2, T3, T4> CreateActionMethod<T1, T2, T3, T4>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1, T2, T3, T4> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1, T2, T3, T4>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            var created = new ScriptActionMethod<T1, T2, T3, T4>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1, T2, T3, T4> CreateActionMethod<T1, T2, T3, T4>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateActionMethod<T1, T2, T3, T4>(typeName, methodName);
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5> CreateActionMethod<T1, T2, T3, T4, T5>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1, T2, T3, T4, T5> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1, T2, T3, T4, T5>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            var created = new ScriptActionMethod<T1, T2, T3, T4, T5>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5> CreateActionMethod<T1, T2, T3, T4, T5>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateActionMethod<T1, T2, T3, T4, T5>(typeName, methodName);
        }


        public ScriptActionMethod<T1, T2, T3, T4, T5, T6> CreateAction<T1, T2, T3, T4, T5, T6>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1, T2, T3, T4, T5, T6> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1, T2, T3, T4, T5, T6>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 6, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6)]);
            var created = new ScriptActionMethod<T1, T2, T3, T4, T5, T6>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5, T6> CreateAction<T1, T2, T3, T4, T5, T6>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAction<T1, T2, T3, T4, T5, T6>(typeName, methodName);
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7> CreateAction<T1, T2, T3, T4, T5, T6, T7>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 7, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7)]);
            var created = new ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7> CreateAction<T1, T2, T3, T4, T5, T6, T7>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAction<T1, T2, T3, T4, T5, T6, T7>(typeName, methodName);
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> CreateAction<T1, T2, T3, T4, T5, T6, T7, T8>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 8, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8)]);
            var created = new ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> CreateAction<T1, T2, T3, T4, T5, T6, T7, T8>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAction<T1, T2, T3, T4, T5, T6, T7, T8>(typeName, methodName);
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 9, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9)]);
            var created = new ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(typeName, methodName);
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Action);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 10, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10)]);
            var created = new ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(typeName, methodName);
        }

        // func
        public ScriptFuncMethod<TResult> CreateFuncMethod<TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 0);
            var created = new ScriptFuncMethod<TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<TResult> CreateFuncMethod<TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFuncMethod<TResult>(typeName, methodName);
        }

        public ScriptFuncMethod<T1, TResult> CreateFuncMethod<T1, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]);
            var created = new ScriptFuncMethod<T1, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, TResult> CreateFuncMethod<T1, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFuncMethod<T1, TResult>(typeName, methodName);
        }

        public ScriptFuncMethod<T1, T2, TResult> CreateFuncMethod<T1, T2, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, T2, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(T2), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, T2, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]);
            var created = new ScriptFuncMethod<T1, T2, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, T2, TResult> CreateFuncMethod<T1, T2, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFuncMethod<T1, T2, TResult>(typeName, methodName);
        }

        public ScriptFuncMethod<T1, T2, T3, TResult> CreateFuncMethod<T1, T2, T3, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, T2, T3, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, T2, T3, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            var created = new ScriptFuncMethod<T1, T2, T3, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, T2, T3, TResult> CreateFuncMethod<T1, T2, T3, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFuncMethod<T1, T2, T3, TResult>(typeName, methodName);
        }

        public ScriptFuncMethod<T1, T2, T3, T4, TResult> CreateFuncMethod<T1, T2, T3, T4, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, T2, T3, T4, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, T2, T3, T4, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            var created = new ScriptFuncMethod<T1, T2, T3, T4, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, T2, T3, T4, TResult> CreateFuncMethod<T1, T2, T3, T4, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFuncMethod<T1, T2, T3, T4, TResult>(typeName, methodName);
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, TResult> CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, T2, T3, T4, T5, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, T2, T3, T4, T5, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            var created = new ScriptFuncMethod<T1, T2, T3, T4, T5, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, TResult> CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(typeName, methodName);
        }


        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, T2, T3, T4, T5, T6, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, T2, T3, T4, T5, T6, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 6, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult)]);
            var created = new ScriptFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFunc<T1, T2, T3, T4, T5, T6, TResult>(typeName, methodName);
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 7, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult)]);
            var created = new ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(typeName, methodName);
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 8, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult)]);
            var created = new ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(typeName, methodName);
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 9, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult)]);
            var created = new ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(typeName, methodName);
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.Func);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 10, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult)]);
            var created = new ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(typeName, methodName);
        }

        // async_action
        public ScriptAsyncActionMethod CreateAsyncActionMethod(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName);
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 0);
            var created = new ScriptAsyncActionMethod(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod CreateAsyncActionMethod(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncActionMethod(typeName, methodName);
        }

        public ScriptAsyncActionMethod<T1> CreateAsyncActionMethod<T1>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]);
            var created = new ScriptAsyncActionMethod<T1>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1> CreateAsyncActionMethod<T1>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncActionMethod<T1>(typeName, methodName);
        }

        public ScriptAsyncActionMethod<T1, T2> CreateAsyncActionMethod<T1, T2>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1, T2> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1), typeof(T2));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1, T2>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]);
            var created = new ScriptAsyncActionMethod<T1, T2>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1, T2> CreateAsyncActionMethod<T1, T2>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncActionMethod<T1, T2>(typeName, methodName);
        }

        public ScriptAsyncActionMethod<T1, T2, T3> CreateAsyncActionMethod<T1, T2, T3>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1, T2, T3> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1, T2, T3>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            var created = new ScriptAsyncActionMethod<T1, T2, T3>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1, T2, T3> CreateAsyncActionMethod<T1, T2, T3>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncActionMethod<T1, T2, T3>(typeName, methodName);
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4> CreateAsyncActionMethod<T1, T2, T3, T4>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1, T2, T3, T4> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1, T2, T3, T4>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            var created = new ScriptAsyncActionMethod<T1, T2, T3, T4>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4> CreateAsyncActionMethod<T1, T2, T3, T4>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncActionMethod<T1, T2, T3, T4>(typeName, methodName);
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5> CreateAsyncActionMethod<T1, T2, T3, T4, T5>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1, T2, T3, T4, T5> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1, T2, T3, T4, T5>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            var created = new ScriptAsyncActionMethod<T1, T2, T3, T4, T5>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5> CreateAsyncActionMethod<T1, T2, T3, T4, T5>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncActionMethod<T1, T2, T3, T4, T5>(typeName, methodName);
        }


        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6> CreateAsyncAction<T1, T2, T3, T4, T5, T6>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 6, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6)]);
            var created = new ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6> CreateAsyncAction<T1, T2, T3, T4, T5, T6>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncAction<T1, T2, T3, T4, T5, T6>(typeName, methodName);
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 7, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7)]);
            var created = new ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7>(typeName, methodName);
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 8, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8)]);
            var created = new ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(typeName, methodName);
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 9, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9)]);
            var created = new ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(typeName, methodName);
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncAction);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-action", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 10, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10)]);
            var created = new ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(typeName, methodName);
        }

        // async_func
        public ScriptAsyncFuncMethod<TResult> CreateAsyncFuncMethod<TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 0);
            var created = new ScriptAsyncFuncMethod<TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<TResult> CreateAsyncFuncMethod<TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFuncMethod<TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, TResult> CreateAsyncFuncMethod<T1, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]);
            var created = new ScriptAsyncFuncMethod<T1, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, TResult> CreateAsyncFuncMethod<T1, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFuncMethod<T1, TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, T2, TResult> CreateAsyncFuncMethod<T1, T2, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, T2, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(T2), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, T2, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]);
            var created = new ScriptAsyncFuncMethod<T1, T2, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, T2, TResult> CreateAsyncFuncMethod<T1, T2, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFuncMethod<T1, T2, TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, TResult> CreateAsyncFuncMethod<T1, T2, T3, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, T2, T3, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, T2, T3, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            var created = new ScriptAsyncFuncMethod<T1, T2, T3, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, TResult> CreateAsyncFuncMethod<T1, T2, T3, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFuncMethod<T1, T2, T3, TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, T2, T3, T4, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, T2, T3, T4, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            var created = new ScriptAsyncFuncMethod<T1, T2, T3, T4, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            var created = new ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 6, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult)]);
            var created = new ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 7, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult)]);
            var created = new ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 8, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult)]);
            var created = new ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 9, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult)]);
            var created = new ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(typeName, methodName);
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string typeName, string methodName)
        {
            var uniqueKey = new StaticMethodKey(typeName, methodName, MethodKind.AsyncFunc);
            if (self.StaticUniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> uniqueProxy)
            {
                return uniqueProxy;
            }

            var key = CacheKey("async-func", typeName, methodName, typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult));
            if (self.StaticProxies.TryGetValue(key, out var cached))
            {
                return (ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>)cached;
            }

            var (overloads, method) = self.FindStaticMethod(typeName, methodName, 10, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult)]);
            var created = new ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(self, method);
            self.StaticProxies[key] = created;
            if (overloads == 1)
            {
                self.StaticUniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(typeName, methodName);
        }

        #endregion CreateMethod

        #region Invoke

        public void InvokeAction(string typeName, string methodName) =>
            self.CreateActionMethod(typeName, methodName).Invoke();

        public void InvokeAction<T1>(string typeName, string methodName, T1 arg1) =>
            self.CreateActionMethod<T1>(typeName, methodName).Invoke(arg1);

        public void InvokeAction<T1, T2>(string typeName, string methodName, T1 arg1, T2 arg2) =>
            self.CreateActionMethod<T1, T2>(typeName, methodName).Invoke(arg1, arg2);

        public void InvokeAction<T1, T2, T3>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3) =>
            self.CreateActionMethod<T1, T2, T3>(typeName, methodName).Invoke(arg1, arg2, arg3);

        public void InvokeAction<T1, T2, T3, T4>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) =>
            self.CreateActionMethod<T1, T2, T3, T4>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4);

        public void InvokeAction<T1, T2, T3, T4, T5>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) =>
            self.CreateActionMethod<T1, T2, T3, T4, T5>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5);

        public void InvokeAction<T1, T2, T3, T4, T5, T6>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) =>
            self.CreateAction<T1, T2, T3, T4, T5, T6>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6);

        public void InvokeAction<T1, T2, T3, T4, T5, T6, T7>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) =>
            self.CreateAction<T1, T2, T3, T4, T5, T6, T7>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

        public void InvokeAction<T1, T2, T3, T4, T5, T6, T7, T8>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) =>
            self.CreateAction<T1, T2, T3, T4, T5, T6, T7, T8>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

        public void InvokeAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) =>
            self.CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

        public void InvokeAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) =>
            self.CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);

        public TResult InvokeFunc<TResult>(string typeName, string methodName) =>
            self.CreateFuncMethod<TResult>(typeName, methodName).Invoke();

        public TResult InvokeFunc<T1, TResult>(string typeName, string methodName, T1 arg1) =>
            self.CreateFuncMethod<T1, TResult>(typeName, methodName).Invoke(arg1);

        public TResult InvokeFunc<T1, T2, TResult>(string typeName, string methodName, T1 arg1, T2 arg2) =>
            self.CreateFuncMethod<T1, T2, TResult>(typeName, methodName).Invoke(arg1, arg2);

        public TResult InvokeFunc<T1, T2, T3, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3) =>
            self.CreateFuncMethod<T1, T2, T3, TResult>(typeName, methodName).Invoke(arg1, arg2, arg3);

        public TResult InvokeFunc<T1, T2, T3, T4, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) =>
            self.CreateFuncMethod<T1, T2, T3, T4, TResult>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4);

        public TResult InvokeFunc<T1, T2, T3, T4, T5, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) =>
            self.CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5);

        public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) =>
            self.CreateFunc<T1, T2, T3, T4, T5, T6, TResult>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6);

        public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) =>
            self.CreateFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

        public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) =>
            self.CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

        public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) =>
            self.CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

        public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) =>
            self.CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(typeName, methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);

        public Task InvokeAsyncAction(string typeName, string methodName) =>
            self.CreateAsyncActionMethod(typeName, methodName).InvokeAsync();

        public Task InvokeAsyncAction<T1>(string typeName, string methodName, T1 arg1) =>
            self.CreateAsyncActionMethod<T1>(typeName, methodName).InvokeAsync(arg1);

        public Task InvokeAsyncAction<T1, T2>(string typeName, string methodName, T1 arg1, T2 arg2) =>
            self.CreateAsyncActionMethod<T1, T2>(typeName, methodName).InvokeAsync(arg1, arg2);

        public Task InvokeAsyncAction<T1, T2, T3>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3) =>
            self.CreateAsyncActionMethod<T1, T2, T3>(typeName, methodName).InvokeAsync(arg1, arg2, arg3);

        public Task InvokeAsyncAction<T1, T2, T3, T4>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) =>
            self.CreateAsyncActionMethod<T1, T2, T3, T4>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4);

        public Task InvokeAsyncAction<T1, T2, T3, T4, T5>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) =>
            self.CreateAsyncActionMethod<T1, T2, T3, T4, T5>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5);

        public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) =>
            self.CreateAsyncAction<T1, T2, T3, T4, T5, T6>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6);

        public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6, T7>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) =>
            self.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

        public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) =>
            self.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

        public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) =>
            self.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

        public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) =>
            self.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);

        public Task<TResult> InvokeAsyncFunc<TResult>(string typeName, string methodName) =>
            self.CreateAsyncFuncMethod<TResult>(typeName, methodName).InvokeAsync();

        public Task<TResult> InvokeAsyncFunc<T1, TResult>(string typeName, string methodName, T1 arg1) =>
            self.CreateAsyncFuncMethod<T1, TResult>(typeName, methodName).InvokeAsync(arg1);

        public Task<TResult> InvokeAsyncFunc<T1, T2, TResult>(string typeName, string methodName, T1 arg1, T2 arg2) =>
            self.CreateAsyncFuncMethod<T1, T2, TResult>(typeName, methodName).InvokeAsync(arg1, arg2);

        public Task<TResult> InvokeAsyncFunc<T1, T2, T3, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3) =>
            self.CreateAsyncFuncMethod<T1, T2, T3, TResult>(typeName, methodName).InvokeAsync(arg1, arg2, arg3);

        public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) =>
            self.CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4);

        public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) =>
            self.CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5);

        public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) =>
            self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6);

        public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) =>
            self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

        public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) =>
            self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

        public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) =>
            self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

        public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string typeName, string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) =>
            self.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(typeName, methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);

        #endregion Invoke
    }

    private static string CacheKey(string kind, string typeName, string methodName, params Type[] types) =>
        $"{typeName}.{methodName}:{kind}:{string.Join(",", types.Select(type => type.FullName))}";
}
