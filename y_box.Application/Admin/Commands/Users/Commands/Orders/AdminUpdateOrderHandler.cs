using MediatR;
using y_box.Application.Common.DTOs;
using y_box.Application.Interfaces;

namespace y_box.Application.Admin.Commands.Users.Commands.Orders;

public class AdminUpdateOrderHandler : IRequestHandler<AdminUpdateOrderCommand, StatusResult>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IJwtValidator _tokenValidator;

    public AdminUpdateOrderHandler(IOrderRepository orderRepository, IJwtValidator tokenValidator)
    {
        _orderRepository = orderRepository;
        _tokenValidator = tokenValidator;
    }

    public async Task<StatusResult> Handle(AdminUpdateOrderCommand request, CancellationToken cancellationToken)
    {
        // Security Gate: Verify the requester's role to prevent non-admin users from modifying order states
        var role = _tokenValidator.GetRoleFromToken(request.Token);
        if (role?.ToLower() != "admin") return StatusResult.Failure("Unauthorized");

        // Integrity Check: Confirm the order exists in the system before attempting any modifications
        var order = await _orderRepository.GetById(request.OrderId);
        if (order == null) return StatusResult.Failure($"Замовлення {request.OrderId} не знайдено");

        try 
        {
            // Data Type Synchronization: Convert the incoming integer status to a string 
            // to match the database schema requirements (resolving a photo-related logic error mentioned in notes)
            order.Status = request.Status.ToString(); 
        
            // Persistence: Commit the updated order entity back to the database
            await _orderRepository.Update(order);
            return StatusResult.SuccessResult();
        }
        catch (Exception ex)
        {
            // Error Handling: Capture database concurrency or connectivity issues
            return StatusResult.Failure($"Помилка: {ex.Message}");
        }
    }
}