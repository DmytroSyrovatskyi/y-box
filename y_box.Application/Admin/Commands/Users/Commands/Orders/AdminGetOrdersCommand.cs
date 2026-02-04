using MediatR;
using y_box.Application.Common.DTOs;

namespace y_box.Application.Admin.Commands.Users.Commands.Orders;

public class AdminGetOrdersCommand : IRequest<StatusResult>
{
    public string Token { get; set; }
}