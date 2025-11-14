namespace API.Response;

public class ErrorResponseDto
{
    public string Code { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; }
    public ErrorData Data { get; set; }
}

public class ErrorData
{
    public int Status { get; set; }
    public string Message { get; set; }
}