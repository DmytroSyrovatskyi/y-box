namespace y_box.Application.Users.DTOs;

public class UserDataResult
{
    public bool Success { get; set; }
    public UserDataDto? Data { get; set; }
    public List<string> Errors { get; set; } = new();

    public static UserDataResult SuccessResult(UserDataDto data) => new() 
    { 
        Success = true, 
        Data = data 
    };

    public static UserDataResult Failure(string error) => new() 
    { 
        Success = false, 
        Errors = new List<string> { error } 
    };
}