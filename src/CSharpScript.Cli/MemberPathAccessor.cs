using System.Reflection;

namespace CSharpScript.Cli;

/// <summary>
/// 非脚本对象的成员路径读写：沿点号逐级走公开实例字段与属性。
/// 脚本对象走 <see cref="ScriptObject"/> 的缓存委托、脚本句柄走静态成员缓存，
/// 只有宿主 .NET 实例（含调用结果）退回到这里的反射。
/// </summary>
internal static class MemberPathAccessor
{
    public static object? Read(object target, string path)
    {
        object? current = target;
        foreach (var name in path.Split('.'))
        {
            if (current is null)
            {
                throw new CliUsageException($"成员路径 {path} 中途遇到 null");
            }

            current = Get(current, name);
        }

        return current;
    }

    public static void Write(object target, string path, object? value)
    {
        var segments = path.Split('.');
        var current = target;

        for (var index = 0; index < segments.Length - 1; index++)
        {
            current = Get(current, segments[index]);
            if (current is null)
            {
                throw new CliUsageException($"成员路径 {path} 中途遇到 null");
            }

            if (current.GetType().IsValueType)
            {
                throw new CliUsageException($"无法写入 {segments[index]}：值类型成员取到的是副本，写入不会回传到变量");
            }
        }

        var type = current.GetType();
        var name = segments[^1];
        switch (FindMember(type, name))
        {
            case FieldInfo field:
                field.SetValue(current, value);
                break;

            case PropertyInfo property when property.SetMethod is not null:
                property.SetValue(current, value);
                break;

            case PropertyInfo property:
                throw new CliUsageException($"{type.Name}.{property.Name} 没有 setter，无法写入");

            default:
                throw new CliUsageException($"{type.Name} 上不存在公开成员: {name}");
        }
    }

    private static object? Get(object target, string name)
    {
        var type = target.GetType();
        return FindMember(type, name) switch
        {
            FieldInfo field => field.GetValue(target),
            PropertyInfo property => property.GetValue(target),
            _ => throw new CliUsageException($"{type.Name} 上不存在公开成员: {name}")
        };
    }

    private static MemberInfo? FindMember(Type type, string name) =>
        type.GetMember(
            name,
            MemberTypes.Field | MemberTypes.Property,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy).FirstOrDefault();
}
