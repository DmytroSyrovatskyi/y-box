using MediatR;
using y_box.Application.Users.DTOs;

namespace y_box.Application.Users.Commands.LoginRegistrUser;

public class LoginUserCommand : IRequest<AuthResult>
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}