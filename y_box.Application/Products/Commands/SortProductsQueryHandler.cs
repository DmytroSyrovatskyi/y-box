using MediatR;
using y_box.Application.Common.DTOs;
using y_box.Application.Products.DTOs;
using y_box.Application.Products.Queries;
using y_box.Application.Interfaces;

namespace y_box.Application.Products.Commands;

public class SortProductsQueryHandler : IRequestHandler<SortProductsQuery, ProductListResult>
{
    private readonly IProductRepository _productRepository;

    public SortProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductListResult> Handle(SortProductsQuery request, CancellationToken cancellationToken)
    {
        try 
        {
            var products = await _productRepository.GetSortedProductsAsync(request.Category, request.Filters);

            var dtos = products.Select(p => new BaseProductDto
            {
                ProductId = p.Id,
                ProductName = p.Title,
                Price = p.Price,
                ImgPath = p.ImgPath
            }).ToList();

            return ProductListResult.SuccessResult(dtos);
        }
        catch (Exception)
        {
            return ProductListResult.Failure("An error occurred while sorting products.");
        }
    }
}