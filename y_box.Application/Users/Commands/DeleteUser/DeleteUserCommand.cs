using MediatR;
using y_box.Application.Common.DTOs;

namespace y_box.Application.Users.Commands.DeleteUser;

public class DeleteUserCommand : IRequest<StatusResult>
{
    public string Token { get; set; }
}