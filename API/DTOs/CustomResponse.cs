namespace API.DTOs;

public abstract class CustomResponse<T>
{
    public string Code { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
}

public class SuccessResponse<T> : CustomResponse<T>
{
    public SuccessResponse(string message, T data)
    {
        Success = true;
        Data = data;
        Message = message;
        Code = "00";
    }
}
public class FailureResponse<T> : CustomResponse<T>
{
    public FailureResponse(string code, string message, T data)
    {
        Success = false;
        Data = data;
        Message = message;
        Code = code;
    }
}