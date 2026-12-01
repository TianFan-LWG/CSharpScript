namespace CSharpScript.Preprocessing;

public sealed record ImportStatement(string Path, int Line, int Column);
