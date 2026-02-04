using MediatR;
using y_box.Application.Interfaces;
using y_box.Application.Orders.DTOs;
using System.Linq; // Important for LINQ

namespace y_box.Application.Orders.Commands;

public class OrdersUserCommandHendler : IRequestHandler<OrdersUserCommand, List<OrdersResult>>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IJwtValidator _jwtValidator;
    private readonly IProductRepository _productRepository;

    public OrdersUserCommandHendler(
        IUserRepository userRepository, 
        IJwtService jwtService, 
        IJwtValidator jwtValidator,
        IProductRepository productRepository)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _jwtValidator = jwtValidator;
        _productRepository= productRepository;
    }

    public async Task<List<OrdersResult>> Handle(
        OrdersUserCommand request,
        CancellationToken cancellationToken)
    {
        int? userId = _jwtValidator.GetUserIdFromToken(request.Token);

        if (!userId.HasValue)
            throw new UnauthorizedAccessException("Invalid token");

        var orders = await _userRepository.GetOrdersByUserIdAsync(userId.Value);
        
        var response = new List<OrdersResult>();

        foreach (var order in orders)
        {
            // 1. Deserialize the JSON list of IDs (e.g., [1, 1, 5])
            var productIds = string.IsNullOrEmpty(order.UserCart)
                ? new List<int>()
                : System.Text.Json.JsonSerializer.Deserialize<List<int>>(order.UserCart);

            // 2. Get the unique product objects from DB
            // (If IDs are [1, 1], repository might only return one object for ID 1)
            var uniqueProducts = await _productRepository.GetProductsByIdsAsync(productIds); 

            // 3. Reconstruct the full list including duplicates
            // We loop through the original IDs to preserve quantity (e.g. 2x RAM)
            var fullProductList = new List<Domain.Entities.Product>();
            
            if (productIds != null)
            {
                foreach (var id in productIds)
                {
                    // Find the product details for this ID
                    var product = uniqueProducts.FirstOrDefault(p => p.Id == id);
                    if (product != null)
                    {
                        fullProductList.Add(product);
                    }
                }
            }

            response.Add(new OrdersResult
            {
                Id = order.Id,
                IdUser = order.UserId,
                Street = order.Street,
                City = order.City,
                Zip = order.Zip,
                PayType = order.PayType,
                Status = order.Status,
                SummCart = order.SummCart,
                Products = fullProductList,
                CreatedAt = order.CreatedAt
            });
        }

        // Sort by newest first
        return response.OrderByDescending(o => o.CreatedAt).ToList();
    }
}