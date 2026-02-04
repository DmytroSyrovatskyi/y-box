namespace y_box.Application.Interfaces;

public interface IJwtValidator
{
    Task<bool> IsValidAsync(string token);
    int? GetUserIdFromToken(string token);
    string GetRoleFromToken(string token);
}