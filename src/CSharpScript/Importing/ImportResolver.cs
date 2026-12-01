using CSharpScript.Exceptions;
using CSharpScript.Preprocessing;

namespace CSharpScript.Importing;

public sealed class ImportResolver
{
    private static readonly StringComparer PathComparer =
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    private readonly IReadOnlyList<string> _searchPaths;
    private readonly Dictionary<string, ScriptSource> _cache = new(PathComparer);

    public ImportResolver(IEnumerable<string>? searchPaths = null)
    {
        _searchPaths = searchPaths?.ToArray() ?? [];
    }

    public IReadOnlyList<ScriptSource> ResolveFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var fullPath = Path.GetFullPath(path);
        var output = new List<ScriptSource>();
        VisitFile(fullPath, output, []);
        return output;
    }

    public IReadOnlyList<ScriptSource> ResolveSource(string name, string text, string? baseDirectory = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(text);

        var directory = baseDirectory ?? Directory.GetCurrentDirectory();
        var virtualPath = Path.GetFullPath(Path.Combine(directory, name));
        var output = new List<ScriptSource>();
        VisitSource(virtualPath, text, output, []);
        return output;
    }

    private void VisitFile(string path, List<ScriptSource> output, List<string> stack)
    {
        var canonical = Path.GetFullPath(path);
        if (_cache.TryGetValue(canonical, out var cached))
        {
            if (output.All(x => !PathComparer.Equals(x.Path, canonical)))
            {
                output.Add(cached);
            }

            return;
        }

        EnsureNoCycle(canonical, stack);

        if (!File.Exists(canonical))
        {
            throw new ScriptImportException($"脚本文件不存在: {canonical}");
        }

        var text = File.ReadAllText(canonical);
        VisitSource(canonical, text, output, stack);
    }

    private void VisitSource(string canonical, string text, List<ScriptSource> output, List<string> stack)
    {
        stack.Add(canonical);
        var preprocessed = SourcePreprocessor.Preprocess(text);

        foreach (var import in preprocessed.Imports)
        {
            var resolved = ResolveImportPath(import.Path, canonical);
            VisitFile(resolved, output, stack);
        }

        stack.RemoveAt(stack.Count - 1);

        var source = new ScriptSource(canonical, preprocessed.Source);
        _cache[canonical] = source;
        if (output.All(x => !PathComparer.Equals(x.Path, canonical)))
        {
            output.Add(source);
        }
    }

    private void EnsureNoCycle(string canonical, List<string> stack)
    {
        var index = stack.FindIndex(x => PathComparer.Equals(x, canonical));
        if (index < 0)
        {
            return;
        }

        var chain = string.Join(" -> ", stack.Skip(index).Append(canonical).Select(Path.GetFileName));
        throw new ScriptImportException($"检测到循环导入: {chain}");
    }

    private string ResolveImportPath(string importPath, string currentFile)
    {
        if (Path.IsPathRooted(importPath))
        {
            return Path.GetFullPath(importPath);
        }

        var currentDirectory = Path.GetDirectoryName(currentFile) ?? Directory.GetCurrentDirectory();
        var candidate = Path.GetFullPath(Path.Combine(currentDirectory, importPath));
        if (File.Exists(candidate))
        {
            return candidate;
        }

        foreach (var searchPath in _searchPaths)
        {
            var full = Path.GetFullPath(Path.Combine(searchPath, importPath));
            if (File.Exists(full))
            {
                return full;
            }
        }

        throw new ScriptImportException(
            $"无法解析导入 \"{importPath}\"（来自 {currentFile}）；已查找当前目录与 {_searchPaths.Count} 个搜索路径");
    }
}
