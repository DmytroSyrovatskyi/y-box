using MediatR;
using y_box.Application.Carts.DTOs;
namespace y_box.Application.Carts.Command;

public class AddCartCommand : IRequest<AddToCartResult>
{
    public int idPage { get; set; }
    public string token { get; set; }
}