using MediatR;
using y_box.Domain.Entities;

namespace y_box.Application.Orders.Commands;

public class AddOrdersCommand : IRequest<Order>
{
    public string? Token { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public string Zip { get; set; }
    public int PayType { get; set; }
    
    public string CardName { get; set; }
    public string CardNumber { get; set; }
}