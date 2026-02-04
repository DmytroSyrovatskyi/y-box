using y_box.Application.Common.DTOs;
using y_box.Application.Products.DTOs;
using MediatR;

namespace y_box.Application.Products.Queries;

public class SortProductsQuery : IRequest<ProductListResult>
{
    public string Category { get; set; } = string.Empty;
    public Dictionary<string, List<string>> Filters { get; set; } = new();

    public SortProductsQuery() { }

    public SortProductsQuery(string category, Dictionary<string, List<string>> filters)
    {
        Category = category;
        Filters = filters;
    }
}