using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CSharpScript.Tests.Compilation;

internal static class TestCompilation
{
    internal static string Rewrite(string source)
    {
        var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Preview));
        return new CSharpScript.Rewriting.PublicSyntaxRewriter().Visit(tree.GetRoot())!.ToFullString();
    }

    internal static IReadOnlyList<Diagnostic> Errors(string source)
    {
        var tree = CSharpSyntaxTree.ParseText(Rewrite(source), new CSharpParseOptions(LanguageVersion.Preview));
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Select(x => MetadataReference.CreateFromFile(x));
        var compilation = CSharpCompilation.Create(
            "RewriteTest",
            [tree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        return compilation.GetDiagnostics().Where(x => x.Severity == DiagnosticSeverity.Error).ToArray();
    }
}
