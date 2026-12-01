using CSharpScript.Preprocessing;

namespace CSharpScript.Tests.Preprocessing;

public class SourcePreprocessorTests
{
    [Fact]
    public void Preprocess_RemovesImportAndRecordsLocation()
    {
        var source = "import \"lib.scs\";\nclass X { }";

        var result = SourcePreprocessor.Preprocess(source);

        var import = Assert.Single(result.Imports);
        Assert.Equal("lib.scs", import.Path);
        Assert.Equal(1, import.Line);
        Assert.Equal(1, import.Column);
        Assert.DoesNotContain("import", result.Source);
        Assert.EndsWith("class X { }", result.Source);
    }

    [Fact]
    public void Preprocess_PreservesLineNumbers()
    {
        var source = "using System;\nimport \"a.scs\";\nclass X { }";

        var result = SourcePreprocessor.Preprocess(source);

        var lines = result.Source.Split('\n');
        Assert.Equal(3, lines.Length);
        Assert.Equal("using System;", lines[0]);
        Assert.StartsWith("class X { }", lines[2]);
    }

    [Fact]
    public void Preprocess_KeepsMultipleImportsInOrder()
    {
        var source = "import \"a.scs\";\nimport \"b.scs\";\nimport @\"c.scs\";\n";

        var result = SourcePreprocessor.Preprocess(source);

        Assert.Equal(new[] { "a.scs", "b.scs", "c.scs" }, result.Imports.Select(x => x.Path));
        Assert.Equal(new[] { 1, 2, 3 }, result.Imports.Select(x => x.Line));
    }

    [Fact]
    public void Preprocess_IgnoresImportsInsideLiteralsAndComments()
    {
        var source = """""
            var a = "import \"fake1.scs\";";
            var b = @"import ""fake2.scs"";";
            var c = """"import "fake3.scs";"""";
            // import "fake4.scs";
            /* import "fake5.scs"; */
            var d = '"';
            import "real.scs";
            """"";

        var result = SourcePreprocessor.Preprocess(source);

        var import = Assert.Single(result.Imports);
        Assert.Equal("real.scs", import.Path);
        Assert.Equal(7, import.Line);
    }

    [Fact]
    public void Preprocess_DoesNotTreatIdentifierAsImport()
    {
        var source = "var import = 3;\nSystem.Console.WriteLine(import);";

        var result = SourcePreprocessor.Preprocess(source);

        Assert.Empty(result.Imports);
        Assert.Equal(source, result.Source);
    }

    [Fact]
    public void Preprocess_UnescapesPath()
    {
        var result = SourcePreprocessor.Preprocess("import \"a\\\\b.scs\";");

        Assert.Equal("a\\b.scs", Assert.Single(result.Imports).Path);
    }

    [Fact]
    public void Preprocess_ReturnsSourceUnchangedWhenNoImport()
    {
        const string source = "class X { public int Value => 1; }";

        var result = SourcePreprocessor.Preprocess(source);

        Assert.Empty(result.Imports);
        Assert.Equal(source, result.Source);
    }

    [Fact]
    public void Preprocess_LeavesMalformedImportForCompilerDiagnostics()
    {
        var source = "import a.scs;\nclass X { }";

        var result = SourcePreprocessor.Preprocess(source);

        Assert.Empty(result.Imports);
        Assert.Equal(source, result.Source);
    }
}
