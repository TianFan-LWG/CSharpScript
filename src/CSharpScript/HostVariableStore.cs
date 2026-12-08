using System.Collections.Concurrent;

namespace CSharpScript;

public static class HostVariableStore
{
    private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, object?>> Stores =
        new(StringComparer.Ordinal);

    public static void Initialize(string id, IEnumerable<KeyValuePair<string, object?>> variables)
    {
        if (!Stores.TryGetValue(id, out var store))
        {
            store = new ConcurrentDictionary<string, object?>(StringComparer.Ordinal);
            if (!Stores.TryAdd(id, store))
            {
                store = Stores[id];
            }
        }

        foreach (var pair in variables)
        {
            store[pair.Key] = pair.Value;
        }
    }

    public static T Get<T>(string id, string name)
    {
        var value = GetStore(id).TryGetValue(name, out var stored)
            ? stored
            : throw new KeyNotFoundException($"主程序变量 {name} 不存在");

        if (value is T typed)
        {
            return typed;
        }

        return (T)value!;
    }

    public static void Set<T>(string id, string name, T value)
    {
        GetStore(id)[name] = value;
    }

    internal static void Remove(string id) => Stores.TryRemove(id, out _);

    private static ConcurrentDictionary<string, object?> GetStore(string id) =>
        Stores.TryGetValue(id, out var store)
            ? store
            : throw new InvalidOperationException("脚本宿主已释放，无法访问主程序变量");
}
