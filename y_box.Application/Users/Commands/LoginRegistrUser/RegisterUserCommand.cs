using MediatR;
using y_box.Application.Users.DTOs;
namespace y_box.Application.Users.Commands.LoginRegistrUser;


public class RegisterUserCommand : IRequest<AuthResult>
{
    public string Username { get; set; }
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string PhoneNumber { get; set; }
}