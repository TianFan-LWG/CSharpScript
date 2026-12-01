namespace CSharpScript.Exceptions;

public sealed class ScriptImportException : Exception
{
    public ScriptImportException(string message) : base(message)
    {
    }

    public ScriptImportException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
