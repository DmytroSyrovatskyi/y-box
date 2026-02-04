namespace y_box.Application.Users.DTOs;

public class AuthResult
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string? UserName { get; set; }
    public List<string> Errors { get; set; } = new();

    // Статичні методи для зручності
    public static AuthResult SuccessResult(string token, string userName) => new() 
    { 
        Success = true, 
        Token = token, 
        UserName = userName 
    };

    public static AuthResult Failure(string error) => new() 
    { 
        Success = false, 
        Errors = new List<string> { error } 
    };
    
}