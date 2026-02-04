using MediatR;
using y_box.Application.Common.DTOs;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;

namespace y_box.Application.Admin.Commands.Products;

public class UpdateProductCommand : IRequest<StatusResult>, IAdminRequest
{
    public string Token { get; set; }
    public Product Product { get; set; }

    public UpdateProductCommand(Product product, string token)
    {
        Product = product;
        Token = token;
    }
}