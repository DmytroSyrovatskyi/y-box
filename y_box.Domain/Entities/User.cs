namespace y_box.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string PhoneNumber { get; set; }
    public string Role { get; set; }
    
    public void UpdatePassword(string newPassword)
    {
        this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
    }
}