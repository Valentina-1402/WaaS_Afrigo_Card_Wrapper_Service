namespace API.Response;

public sealed class CustomException : Exception
{
    public string Code;
    public CustomException(string code, string message) : base(message)
    {
        Code = code;
    }
    public CustomException(string code) : base(code)
    {
    }
}