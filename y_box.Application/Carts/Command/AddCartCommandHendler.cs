using y_box.Application.Carts.DTOs;
using MediatR;
using y_box.Application.Interfaces;
using System.Text.Json;
using y_box.Domain.Entities;

namespace y_box.Application.Carts.Command;
public class AddCartCommandHendler : IRequestHandler<AddCartCommand, AddToCartResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtValidator _jwtValidator;
    private readonly ICartRepository _cartRepository;

    public AddCartCommandHendler(IUserRepository userRepository, IJwtValidator jwtValidator, ICartRepository cartRepository)
    {
        _userRepository = userRepository;
        _jwtValidator = jwtValidator;
        _cartRepository = cartRepository;
    }

    public async Task<AddToCartResult> Handle(AddCartCommand request, CancellationToken cancellationToken)
    {
        // 1. Validate the JWT token
        var isValid = await _jwtValidator.IsValidAsync(request.token);
        if (!isValid)
            return AddToCartResult.Failure("Invalid or expired token");
    
        // 2. Extract user ID from token
        var userId = _jwtValidator.GetUserIdFromToken(request.token);
        if (userId == null)
            return AddToCartResult.Failure("User ID not found in token");

        // 3. Verify user existence
        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null)
            return AddToCartResult.Failure("User not found");

        // 4. Retrieve or create the user's cart
        var cart = await _cartRepository.GetCartByUserIdAsync(userId.Value);

        if (cart == null)
        {
            // Case: User doesn't have a cart yet
            cart = new Cart
            {
                IdUser = userId.Value,
                JsonProduct = JsonSerializer.Serialize(new List<int> { request.idPage })
            };
            await _cartRepository.CreateCartAsync(cart);
        }
        else
        {
            // Case: Update existing cart
            var productIds = string.IsNullOrWhiteSpace(cart.JsonProduct)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(cart.JsonProduct) ?? new List<int>();

            if (!productIds.Contains(request.idPage))
            {
                productIds.Add(request.idPage);
                cart.JsonProduct = JsonSerializer.Serialize(productIds);
                await _cartRepository.UpdateCartAsync(cart);
            }
        }

        return AddToCartResult.SuccessResult(request.token, user.Username, request.idPage);
    }
}
