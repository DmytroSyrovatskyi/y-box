using MediatR;
using y_box.Application.Common.DTOs;
using y_box.Application.Interfaces;

namespace y_box.Application.Admin.Commands.Users.Commands.Orders;

public class AdminGetOrdersHandler : IRequestHandler<AdminGetOrdersCommand, StatusResult>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IJwtValidator _tokenValidator;

    public AdminGetOrdersHandler(IOrderRepository orderRepository, IJwtValidator tokenValidator)
    {
        _orderRepository = orderRepository;
        _tokenValidator = tokenValidator;
    }

    public async Task<StatusResult> Handle(AdminGetOrdersCommand request, CancellationToken cancellationToken)
    {
        // Claims Extraction: Retrieve the role directly from the provided JWT token
        var role = _tokenValidator.GetRoleFromToken(request.Token);
    
        // Security Guard: Implementing a secondary role check within the handler to ensure 
        // that only users with the "admin" role (case-insensitive) can access global order data.
        if (string.IsNullOrEmpty(role) || !role.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            return StatusResult.Failure("Доступ заборонено: ви не є адміністратором");
        }

        try 
        {
            // Data Retrieval: Fetching all order records from the repository
            var orders = await _orderRepository.GetAll();
        
            // UI Optimization: Sorting orders by creation date in descending order 
            // so the admin sees the most recent transactions first.
            return StatusResult.SuccessResult(orders.OrderByDescending(o => o.CreatedAt).ToList());
        }
        catch (Exception ex)
        {
            // Exception Shielding: Encapsulating database or connection errors into a controlled failure result
            return StatusResult.Failure($"Помилка завантаження замовлень: {ex.Message}");
        }
    }
}