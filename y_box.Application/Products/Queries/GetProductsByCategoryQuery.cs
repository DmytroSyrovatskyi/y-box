using MediatR;
using y_box.Application.Products.DTOs;

namespace y_box.Application.Products.Queries;

public class GetProductsByCategoryQuery : IRequest<ProductListResult>
{
    public string Category { get; set; } = string.Empty;

    public GetProductsByCategoryQuery() {}

    public GetProductsByCategoryQuery(string category)
    {
        Category = category;
    }
}