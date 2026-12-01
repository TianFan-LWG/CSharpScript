using System.Reflection;
using Microsoft.CodeAnalysis;

namespace CSharpScript;

public sealed class ScriptEngineOptions
{
    public IList<string> SearchPaths { get; } = new List<string>();

    public IList<Assembly> ExtraAssemblies { get; } = new List<Assembly>();

    public IList<MetadataReference> ExtraReferences { get; } = new List<MetadataReference>();

    public IDictionary<string, object?> HostVariables { get; } =
        new Dictionary<string, object?>(StringComparer.Ordinal);
}
