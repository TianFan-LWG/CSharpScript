using System.Reflection;
using CSharpScript.Compilation;
using CSharpScript.Importing;
using Microsoft.CodeAnalysis;

namespace CSharpScript;

public sealed class ScriptEngine : IDisposable
{
    private readonly object _gate = new();
    private readonly List<CompiledScript> _scripts = [];
    private readonly ImportResolver _resolver;
    private readonly ScriptCompiler _compiler;
    private readonly string _bridgeId = Guid.NewGuid().ToString("N");
    private bool _disposed;

    public ScriptEngine(ScriptEngineOptions? options = null)
    {
        options ??= new ScriptEngineOptions();
        _resolver = new ImportResolver(options.SearchPaths);
        HostVariableStore.Initialize(_bridgeId, options.HostVariables);

        var references = options.ExtraReferences
            .Concat(options.ExtraAssemblies.Select(assembly =>
                MetadataReference.CreateFromFile(assembly.Location)));
        _compiler = new ScriptCompiler(references, _bridgeId);
    }

    public T GetHostVariable<T>(string name)
    {
        ThrowIfDisposed();
        return HostVariableStore.Get<T>(_bridgeId, name);
    }

    public object? GetHostVariable(string name) => GetHostVariable<object?>(name);

    public void SetHostVariable<T>(string name, T value)
    {
        ThrowIfDisposed();
        HostVariableStore.Set(_bridgeId, name, value);
    }

    public void SetHostVariable(string name, object? value) => SetHostVariable<object?>(name, value);

    public CompiledScript LoadFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var sources = _resolver.ResolveFile(path);
        return Compile(sources, Path.GetFileNameWithoutExtension(path));
    }

    public Task<CompiledScript> LoadFileAsync(string path, CancellationToken cancellationToken = default) =>
        Task.Run(() => LoadFile(path), cancellationToken);

    public CompiledScript LoadSource(string name, string source, string? baseDirectory = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(source);
        var sources = _resolver.ResolveSource(name, source, baseDirectory);
        return Compile(sources, Path.GetFileNameWithoutExtension(name));
    }

    public Task<CompiledScript> LoadSourceAsync(
        string name,
        string source,
        string? baseDirectory = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => LoadSource(name, source, baseDirectory), cancellationToken);

    public ScriptMethod CreateMethod(CompiledScript script, string typeName, string methodName, int? parameterCount = null)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(script);
        return script.CreateMethod(typeName, methodName, parameterCount);
    }

    public ScriptMethod CreateMethod(CompiledScript script, string qualifiedName, int? parameterCount = null)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(script);
        return script.CreateMethod(qualifiedName, parameterCount);
    }

    public ScriptMethod CreateMethod(CompiledScript script, string typeName, string methodName, Type[] parameterTypes)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(script);
        return script.CreateMethod(typeName, methodName, parameterTypes);
    }

    public ScriptMethod CreateMethod(CompiledScript script, string qualifiedName, Type[] parameterTypes)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(script);
        return script.CreateMethod(qualifiedName, parameterTypes);
    }

    public ScriptObject CreateObject(CompiledScript script, string typeName, params object?[]? args)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(script);
        return script.CreateObject(typeName, args);
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            foreach (var script in _scripts)
            {
                script.Dispose();
            }

            _scripts.Clear();
            HostVariableStore.Remove(_bridgeId);
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    private CompiledScript Compile(IReadOnlyList<ScriptSource> sources, string name)
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            var assemblyName = $"CSharpScript.User.{Guid.NewGuid():N}";
            var loaded = _compiler.Compile(sources, assemblyName);
            var script = new CompiledScript(loaded);
            _scripts.Add(script);
            return script;
        }
    }
}
