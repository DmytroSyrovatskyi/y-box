using MediatR;
using y_box.Application.Products.DTOs;

namespace y_box.Application.Products.Queries;

public class GetProductByIdQuery : IRequest<ProductDetailsResult>
{
    public string Category { get; set; } = string.Empty;

    public string Id { get; set; } = string.Empty;

    public GetProductByIdQuery() {}

    public GetProductByIdQuery(string id, string category)
    {
        Id = id;
        Category = category;
    }
}