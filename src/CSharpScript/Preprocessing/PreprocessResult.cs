namespace CSharpScript.Preprocessing;

public sealed record PreprocessResult(string Source, IReadOnlyList<ImportStatement> Imports);
