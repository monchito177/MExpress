namespace MExpress.Application.Common.Wrappers;

public class ApiResponse<T>
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = [];
    public T? Data { get; set; }

    public static ApiResponse<T> Success(T data, string message = "Operación exitosa")
    {
        return new ApiResponse<T>
        {
            Succeeded = true,
            Message = message,
            Data = data
        };
    }

    public static ApiResponse<T> Failure(string error)
    {
        return new ApiResponse<T>
        {
            Succeeded = false,
            Errors = [error]
        };
    }

    public static ApiResponse<T> Failure(List<string> errors)
    {
        return new ApiResponse<T>
        {
            Succeeded = false,
            Errors = errors
        };
    }
}

public class ApiResponse
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = [];

    public static ApiResponse Success(string message = "Operación exitosa")
    {
        return new ApiResponse
        {
            Succeeded = true,
            Message = message
        };
    }

    public static ApiResponse Failure(string error)
    {
        return new ApiResponse
        {
            Succeeded = false,
            Errors = [error]
        };
    }
}