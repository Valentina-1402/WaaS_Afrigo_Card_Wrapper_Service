namespace API.Response;

public class UnauthorizedResponse
{
    public string Code { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; }
    public object Data { get; set; }
}