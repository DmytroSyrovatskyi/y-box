using y_box.Application.Common.DTOs;
using MediatR;
namespace y_box.Application.Users.Commands.ChangeUserNameOrPhoneNumber;

public class ChangeNameNumberCommand:IRequest<StatusResult>
{
    public string? Token { get; set; }
    public string Username { get; set; }
    public string PhoneNumber { get; set; }
}