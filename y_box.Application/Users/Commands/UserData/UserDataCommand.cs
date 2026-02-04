using MediatR;
using y_box.Application.Users.DTOs;


namespace y_box.Application.Users.Commands.UserData;

public class UserDataCommand : IRequest<UserDataResult>
{
    public string Token { get; set; }
}