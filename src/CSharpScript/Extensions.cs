namespace CSharpScript;

public static class Extensions
{
    extension(CompiledScript self)
    {
        #region CreateMethod

        // action
        public ScriptActionMethod CreateActionMethod(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 0));
        public ScriptActionMethod CreateActionMethod(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 0));
        }

        public ScriptActionMethod<T1> CreateActionMethod<T1>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]));
        public ScriptActionMethod<T1> CreateActionMethod<T1>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]));
        }

        public ScriptActionMethod<T1, T2> CreateActionMethod<T1, T2>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]));
        public ScriptActionMethod<T1, T2> CreateActionMethod<T1, T2>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]));
        }

        public ScriptActionMethod<T1, T2, T3> CreateActionMethod<T1, T2, T3>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        public ScriptActionMethod<T1, T2, T3> CreateActionMethod<T1, T2, T3>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        }

        public ScriptActionMethod<T1, T2, T3, T4> CreateActionMethod<T1, T2, T3, T4>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        public ScriptActionMethod<T1, T2, T3, T4> CreateActionMethod<T1, T2, T3, T4>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        }

        public ScriptActionMethod<T1, T2, T3, T4, T5> CreateActionMethod<T1, T2, T3, T4, T5>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        public ScriptActionMethod<T1, T2, T3, T4, T5> CreateActionMethod<T1, T2, T3, T4, T5>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        }


        // func
        public ScriptFuncMethod<TResult> CreateFuncMethod<TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 0));
        public ScriptFuncMethod<TResult> CreateFuncMethod<TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 0));
        }

        public ScriptFuncMethod<T1, TResult> CreateFuncMethod<T1, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]));
        public ScriptFuncMethod<T1, TResult> CreateFuncMethod<T1, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]));
        }

        public ScriptFuncMethod<T1, T2, TResult> CreateFuncMethod<T1, T2, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]));
        public ScriptFuncMethod<T1, T2, TResult> CreateFuncMethod<T1, T2, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]));
        }

        public ScriptFuncMethod<T1, T2, T3, TResult> CreateFuncMethod<T1, T2, T3, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        public ScriptFuncMethod<T1, T2, T3, TResult> CreateFuncMethod<T1, T2, T3, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        }

        public ScriptFuncMethod<T1, T2, T3, T4, TResult> CreateFuncMethod<T1, T2, T3, T4, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        public ScriptFuncMethod<T1, T2, T3, T4, TResult> CreateFuncMethod<T1, T2, T3, T4, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        }

        public ScriptFuncMethod<T1, T2, T3, T4, T5, TResult> CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        public ScriptFuncMethod<T1, T2, T3, T4, T5, TResult> CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        }


        // async_action
        public ScriptAsyncActionMethod CreateAsyncActionMethod(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 0));
        public ScriptAsyncActionMethod CreateAsyncActionMethod(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 0));
        }

        public ScriptAsyncActionMethod<T1> CreateAsyncActionMethod<T1>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]));
        public ScriptAsyncActionMethod<T1> CreateAsyncActionMethod<T1>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]));
        }

        public ScriptAsyncActionMethod<T1, T2> CreateAsyncActionMethod<T1, T2>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]));
        public ScriptAsyncActionMethod<T1, T2> CreateAsyncActionMethod<T1, T2>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]));
        }

        public ScriptAsyncActionMethod<T1, T2, T3> CreateAsyncActionMethod<T1, T2, T3>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        public ScriptAsyncActionMethod<T1, T2, T3> CreateAsyncActionMethod<T1, T2, T3>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4> CreateAsyncActionMethod<T1, T2, T3, T4>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        public ScriptAsyncActionMethod<T1, T2, T3, T4> CreateAsyncActionMethod<T1, T2, T3, T4>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        }

        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5> CreateAsyncActionMethod<T1, T2, T3, T4, T5>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        public ScriptAsyncActionMethod<T1, T2, T3, T4, T5> CreateAsyncActionMethod<T1, T2, T3, T4, T5>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        }


        // async_func
        public ScriptAsyncFuncMethod<TResult> CreateAsyncFuncMethod<TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 0));
        public ScriptAsyncFuncMethod<TResult> CreateAsyncFuncMethod<TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 0));
        }

        public ScriptAsyncFuncMethod<T1, TResult> CreateAsyncFuncMethod<T1, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]));
        public ScriptAsyncFuncMethod<T1, TResult> CreateAsyncFuncMethod<T1, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 1, [typeof(T1)]));
        }

        public ScriptAsyncFuncMethod<T1, T2, TResult> CreateAsyncFuncMethod<T1, T2, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]));
        public ScriptAsyncFuncMethod<T1, T2, TResult> CreateAsyncFuncMethod<T1, T2, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 2, [typeof(T1), typeof(T2)]));
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, TResult> CreateAsyncFuncMethod<T1, T2, T3, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        public ScriptAsyncFuncMethod<T1, T2, T3, TResult> CreateAsyncFuncMethod<T1, T2, T3, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        public ScriptAsyncFuncMethod<T1, T2, T3, T4, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        }

        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(string typeName, string methodName) =>
            new(self, self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        public ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(string qualifiedName)
        {
            var (typeName, methodName) = CompiledScript.SplitQualifiedName(qualifiedName);
            return new(self, self.FindStaticMethod(typeName, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        }


        #endregion CreateMethod
    }
}
