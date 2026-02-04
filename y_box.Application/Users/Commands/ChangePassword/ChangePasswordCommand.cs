using MediatR;
using y_box.Application.Common.DTOs;

namespace y_box.Application.Users.Commands.ChangePassword;

public class ChangePasswordCommand:IRequest<StatusResult>
{
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
    public string ConfirmPassword { get; set; }
    public string Token { get; set; }
}