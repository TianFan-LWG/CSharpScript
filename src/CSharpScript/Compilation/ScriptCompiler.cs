using System.Text;
using CSharpScript.Exceptions;
using CSharpScript.Importing;
using CSharpScript.Rewriting;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CSharpScript.Compilation;

public sealed class ScriptCompiler
{
    private const string GlobalUsings = """
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        """;

    private readonly IReadOnlyList<MetadataReference> _references;

    public ScriptCompiler(IEnumerable<MetadataReference>? extraReferences = null)
    {
        _references = [.. GetDefaultReferences().Concat(extraReferences ?? [])];
    }

    public LoadedScriptAssembly Compile(IEnumerable<ScriptSource> sources, string assemblyName = "CSharpScript.Dynamic")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assemblyName);

        var sourceList = sources.ToArray();
        if (sourceList.Length == 0)
        {
            throw new ArgumentException("至少需要一个脚本文档", nameof(sources));
        }

        var parseOptions = new CSharpParseOptions(LanguageVersion.Preview);
        var rewriter = new PublicSyntaxRewriter();
        var trees = new[]
            {
                CSharpSyntaxTree.ParseText(GlobalUsings, parseOptions, path: "CSharpScript.GlobalUsings.cs", encoding: Encoding.UTF8)
            }
            .Concat(sourceList.Select(source => CSharpSyntaxTree.ParseText(
                rewriter.Visit(CSharpSyntaxTree.ParseText(source.Text, parseOptions, path: source.Path).GetRoot())!.ToFullString(),
                parseOptions,
                path: source.Path,
                encoding: Encoding.UTF8)))
            .ToArray();

        var hasTopLevelStatements = trees.Any(tree =>
            tree.GetRoot().ChildNodes().Any(node => node is GlobalStatementSyntax));

        var options = new CSharpCompilationOptions(
            hasTopLevelStatements ? OutputKind.ConsoleApplication : OutputKind.DynamicallyLinkedLibrary,
            optimizationLevel: OptimizationLevel.Release,
            allowUnsafe: true,
            nullableContextOptions: NullableContextOptions.Disable,
            concurrentBuild: true,
            deterministic: true);

        var compilation = CSharpCompilation.Create(assemblyName, trees, _references, options);

        using var image = new MemoryStream();
        using var symbols = new MemoryStream();
        var result = compilation.Emit(image, symbols);

        if (!result.Success)
        {
            var errors = result.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
            throw new ScriptCompilationException(errors, assemblyName);
        }

        return LoadedScriptAssembly.Load(image.ToArray(), symbols.ToArray(), assemblyName);
    }

    private static IEnumerable<MetadataReference> GetDefaultReferences()
    {
        if (AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") is not string trustedAssemblies)
        {
            yield return MetadataReference.CreateFromFile(typeof(object).Assembly.Location);
            yield break;
        }

        foreach (var path in trustedAssemblies.Split(Path.PathSeparator))
        {
            if (File.Exists(path))
            {
                yield return MetadataReference.CreateFromFile(path);
            }
        }
    }
}
