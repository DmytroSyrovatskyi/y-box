using MediatR;
using y_box.Application.Common.DTOs;

namespace y_box.Application.Admin.Commands.Users.Commands.Orders;

public class AdminUpdateOrderCommand : IRequest<StatusResult>
{
    public string Token { get; set; }
    public int OrderId { get; set; }
    public int Status { get; set; }
}