using MediatR;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;

namespace y_box.Application.Orders.Commands;

public class AddOrdersCommandHandler : IRequestHandler<AddOrdersCommand, Order>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICartService _cartService;
    private readonly IJwtValidator _jwtValidator;
    private readonly IOrderRepository _orderRepository; 

    public AddOrdersCommandHandler(
        ICartRepository cartRepository, 
        IProductRepository productRepository,
        ICartService cartService, 
        IJwtValidator jwtValidator,
        IOrderRepository orderRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _cartService = cartService;
        _jwtValidator = jwtValidator;
        _orderRepository = orderRepository;
    }

    public async Task<Order> Handle(AddOrdersCommand request, CancellationToken cancellationToken)
    {
        var userId = _jwtValidator.GetUserIdFromToken(request.Token);
        if (userId == null) throw new UnauthorizedAccessException();

        // 1. get cart items
        var cart = await _cartRepository.GetCartByUserIdAsync(userId.Value);
    
        // 2. deserialize cart
        var productIds = string.IsNullOrEmpty(cart?.JsonProduct) 
            ? new List<int>() 
            : System.Text.Json.JsonSerializer.Deserialize<List<int>>(cart.JsonProduct);

        
        if (productIds == null || !productIds.Any())
            throw new Exception("Cart is not valid");

        // 3. Get real info of products
        var products = await _productRepository.GetProductsByIdsAsync(productIds);

        decimal totalSum = products.Sum(p => p.Price); 

        var order = new Order
        {
            UserId = userId.Value,
            Street = request.Street,
            City = request.City,
            Zip = request.Zip,
            SummCart = (int)totalSum,
            CreatedAt = DateTime.UtcNow,
            UserCart = cart.JsonProduct
        };

        await _orderRepository.AddAsync(order);
        await _cartService.ClearCartAsync(request.Token);

        return order;
    }
}