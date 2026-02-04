using MediatR;
using y_box.Application.Orders.DTOs;

namespace y_box.Application.Orders.Commands;

public class OrdersUserCommand: IRequest<List<OrdersResult>>
{
    public string Token { get; set; } = null!;
}