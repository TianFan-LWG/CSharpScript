namespace CSharpScript.Exceptions;

public sealed class ScriptInvocationException : Exception
{
    public ScriptInvocationException(string message) : base(message)
    {
    }

    public ScriptInvocationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
