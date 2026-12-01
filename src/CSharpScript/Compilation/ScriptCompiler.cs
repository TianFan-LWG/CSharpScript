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
    private readonly string? _hostVariablesId;

    public ScriptCompiler(IEnumerable<MetadataReference>? extraReferences = null, string? hostVariablesId = null)
    {
        _references = [.. GetDefaultReferences().Concat(extraReferences ?? [])];
        _hostVariablesId = hostVariablesId;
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
        var generatedTrees = new List<SyntaxTree>
        {
            CSharpSyntaxTree.ParseText(GlobalUsings, parseOptions, path: "CSharpScript.GlobalUsings.cs", encoding: Encoding.UTF8)
        };

        if (_hostVariablesId is not null)
        {
            generatedTrees.Add(CSharpSyntaxTree.ParseText(
                BuildHostBridge(_hostVariablesId),
                parseOptions,
                path: "CSharpScript.HostVars.cs",
                encoding: Encoding.UTF8));
        }

        var trees = generatedTrees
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

    private static string BuildHostBridge(string id) => $$"""
        static class HostVars
        {
            private const string Id = "{{id}}";

            public static object? Get(string name) => global::CSharpScript.HostVariableStore.Get<object?>(Id, name);

            public static T Get<T>(string name) => global::CSharpScript.HostVariableStore.Get<T>(Id, name);

            public static void Set(string name, object? value) => global::CSharpScript.HostVariableStore.Set<object?>(Id, name, value);

            public static void Set<T>(string name, T value) => global::CSharpScript.HostVariableStore.Set<T>(Id, name, value);
        }
        """;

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
