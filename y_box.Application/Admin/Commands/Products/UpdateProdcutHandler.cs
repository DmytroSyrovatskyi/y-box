using MediatR;
using y_box.Application.Common.DTOs;
using y_box.Application.Interfaces;

namespace y_box.Application.Admin.Commands.Products;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, StatusResult>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<StatusResult> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Core Operation: Delegates the entire product entity update to the repository.
            // This usually triggers an Entity Framework 'Update' which tracks changes based on the Primary Key (ID).
            await _productRepository.UpdateProductAsync(request.Product);

            return StatusResult.SuccessResult();
        }
        catch (Exception ex)
        {
            // Error Handling: If the ID does not exist or a database constraint is violated, 
            // the exception is caught and returned as a failure message instead of crashing the process.
            return StatusResult.Failure($"Update failed: {ex.Message}");
        }
    }
}