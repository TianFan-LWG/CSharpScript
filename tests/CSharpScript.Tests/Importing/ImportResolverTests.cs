using CSharpScript.Exceptions;
using CSharpScript.Importing;

namespace CSharpScript.Tests.Importing;

public class ImportResolverTests
{
    [Fact]
    public void ResolveFile_ReturnsDependenciesBeforeImporter()
    {
        using var temp = new TempDirectory();
        var c = temp.Write("c.scs", "class C { }");
        var b = temp.Write("b.scs", "import \"c.scs\";\nclass B { }");
        var a = temp.Write("a.scs", "import \"b.scs\";\nclass A { }");

        var sources = new ImportResolver().ResolveFile(a);

        Assert.Equal(
            [Path.GetFileName(c), Path.GetFileName(b), Path.GetFileName(a)],
            sources.Select(x => Path.GetFileName(x.Path)));
    }

    [Fact]
    public void ResolveFile_DeduplicatesSharedImports()
    {
        using var temp = new TempDirectory();
        temp.Write("d.scs", "class D { }");
        var b = temp.Write("b.scs", "import \"d.scs\";\nclass B { }");
        var c = temp.Write("c.scs", "import \"d.scs\";\nclass C { }");
        var a = temp.Write("a.scs", "import \"b.scs\";\nimport \"c.scs\";\nclass A { }");

        var sources = new ImportResolver().ResolveFile(a);

        Assert.Single(sources, x => Path.GetFileName(x.Path) == "d.scs");
        Assert.Equal(4, sources.Count);
    }

    [Fact]
    public void ResolveFile_ThrowsOnCircularImport()
    {
        using var temp = new TempDirectory();
        var a = temp.Write("a.scs", "import \"b.scs\";\nclass A { }");
        temp.Write("b.scs", "import \"a.scs\";\nclass B { }");

        var exception = Assert.Throws<ScriptImportException>(() => new ImportResolver().ResolveFile(a));

        Assert.Contains("循环导入", exception.Message);
        Assert.Contains("a.scs", exception.Message);
        Assert.Contains("b.scs", exception.Message);
    }

    [Fact]
    public void ResolveFile_ThrowsWhenImportedFileMissing()
    {
        using var temp = new TempDirectory();
        var a = temp.Write("a.scs", "import \"missing.scs\";\nclass A { }");

        var exception = Assert.Throws<ScriptImportException>(() => new ImportResolver().ResolveFile(a));

        Assert.Contains("无法解析导入", exception.Message);
        Assert.Contains("missing.scs", exception.Message);
    }

    [Fact]
    public void ResolveFile_UsesSearchPathsAsFallback()
    {
        using var temp = new TempDirectory();
        var library = temp.Write("shared/lib.scs", "class Lib { }");
        var entry = temp.Write("app/main.scs", "import \"lib.scs\";\nclass App { }");

        var sources = new ImportResolver([Path.Combine(temp.Path, "shared")]).ResolveFile(entry);

        Assert.Equal(2, sources.Count);
        Assert.Equal(Path.GetFullPath(library), sources[0].Path);
    }

    [Fact]
    public void ResolveSource_RemovesImportStatements()
    {
        using var temp = new TempDirectory();
        temp.Write("lib.scs", "class Lib { }");

        var sources = new ImportResolver().ResolveSource(
            "virtual.scs",
            "import \"lib.scs\";\nclass Virtual { }",
            temp.Path);

        Assert.Equal(2, sources.Count);
        Assert.DoesNotContain("import", sources[1].Text);
        Assert.Contains("class Virtual", sources[1].Text);
    }

    [Fact]
    public void ResolveFile_CanResolveSameEntryRepeatedly()
    {
        using var temp = new TempDirectory();
        var entry = temp.Write("main.scs", "class Main { }");
        var resolver = new ImportResolver();

        var first = resolver.ResolveFile(entry);
        var second = resolver.ResolveFile(entry);

        Assert.Single(first);
        Assert.Single(second);
    }

    [Fact]
    public void ResolveFile_ThrowsWhenEntryMissing()
    {
        using var temp = new TempDirectory();

        var exception = Assert.Throws<ScriptImportException>(
            () => new ImportResolver().ResolveFile(Path.Combine(temp.Path, "none.scs")));

        Assert.Contains("脚本文件不存在", exception.Message);
    }
}
