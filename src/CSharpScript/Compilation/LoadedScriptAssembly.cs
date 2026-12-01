using System.Reflection;

namespace CSharpScript.Compilation;

public sealed class LoadedScriptAssembly : IDisposable
{
    private ScriptLoadContext? _context;

    private LoadedScriptAssembly(ScriptLoadContext context, Assembly assembly, string name)
    {
        _context = context;
        Assembly = assembly;
        Name = name;
    }

    public Assembly Assembly { get; }

    public string Name { get; }

    internal static LoadedScriptAssembly Load(byte[] image, byte[] symbols, string name)
    {
        var context = new ScriptLoadContext(name);
        using var imageStream = new MemoryStream(image);
        using var symbolStream = new MemoryStream(symbols);
        var assembly = context.LoadFromStream(imageStream, symbolStream);
        return new LoadedScriptAssembly(context, assembly, name);
    }

    public void Dispose()
    {
        var context = Interlocked.Exchange(ref _context, null);
        context?.Unload();
    }
}
