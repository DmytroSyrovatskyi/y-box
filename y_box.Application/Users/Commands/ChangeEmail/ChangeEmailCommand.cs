using MediatR;
using y_box.Application.Common.DTOs;

namespace y_box.Application.Users.Commands.ChangeEmail;

public class ChangeEmailCommand:IRequest<StatusResult>
{
    public string? Token { get; set; }
    public string NewEmail { get; set; }
}