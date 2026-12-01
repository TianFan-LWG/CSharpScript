using System.Reflection;
using System.Runtime.Loader;

namespace CSharpScript.Compilation;

public sealed class ScriptLoadContext : AssemblyLoadContext
{
    public ScriptLoadContext(string name) : base(name, isCollectible: true)
    {
    }

    protected override Assembly? Load(AssemblyName assemblyName) => null;
}
