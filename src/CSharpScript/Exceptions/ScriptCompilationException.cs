using System.Text;
using Microsoft.CodeAnalysis;

namespace CSharpScript.Exceptions;

public sealed class ScriptCompilationException : Exception
{
    public ScriptCompilationException(IEnumerable<Diagnostic> diagnostics, string assemblyName)
        : this(diagnostics.ToArray(), assemblyName)
    {
    }

    private ScriptCompilationException(IReadOnlyList<Diagnostic> diagnostics, string assemblyName)
        : base(Format(diagnostics, assemblyName))
    {
        Diagnostics = diagnostics;
    }

    public IReadOnlyList<Diagnostic> Diagnostics { get; }

    private static string Format(IReadOnlyList<Diagnostic> diagnostics, string assemblyName)
    {
        var builder = new StringBuilder($"脚本编译失败（{assemblyName}）：{diagnostics.Count} 个错误");
        foreach (var diagnostic in diagnostics)
        {
            builder.AppendLine().Append(diagnostic.ToString());
        }

        return builder.ToString();
    }
}
