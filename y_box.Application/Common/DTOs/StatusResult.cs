namespace y_box.Application.Common.DTOs;

public class StatusResult
{
    public bool Success { get; set; }
    public List<string> Errors { get; set; } = new();
    public object? Data { get; set; } // Додаємо поле для даних

    public static StatusResult SuccessResult(object? data = null) => new() 
    { 
        Success = true, 
        Data = data 
    };

    public static StatusResult Failure(string error) => new() 
    { 
        Success = false, 
        Errors = new List<string> { error } 
    };
}