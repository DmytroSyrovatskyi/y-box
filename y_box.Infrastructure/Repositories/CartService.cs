using System.Text.Json;
using y_box.Application.Interfaces;
using y_box.Application.Common.DTOs;
using y_box.Domain.Entities;

namespace y_box.Infrastructure.Repositories;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepo;
    private readonly IProductRepository _productRepo;
    private readonly IJwtValidator _jwtValidator;

    public CartService(
        ICartRepository cartRepo,
        IProductRepository productRepo,
        IJwtValidator jwtValidator)
    {
        _cartRepo = cartRepo;
        _productRepo = productRepo;
        _jwtValidator = jwtValidator;
    }
    public async Task<Cart> GetCartByUserIdAsync(int userId)
    {
        return await _cartRepo.GetCartByUserIdAsync(userId);
    }

    public async Task<List<BaseProductDto>> GetProductsInUserCartAsync(string token)
    {
        var userId = _jwtValidator.GetUserIdFromToken(token);
        if (userId == null) return new List<BaseProductDto>();

        var cart = await _cartRepo.GetCartByUserIdAsync(userId.Value);
        if (cart == null || string.IsNullOrEmpty(cart.JsonProduct)) return new List<BaseProductDto>();

        var idList = JsonSerializer.Deserialize<List<int>>(cart.JsonProduct) ?? new List<int>();
        var products = await _productRepo.GetProductsByIdsAsync(idList);

        return products.Select(p => new BaseProductDto
        {
            ProductId = p.Id,
            ProductName = p.Title,
            Price = p.Price,
            ImgPath = p.ImgPath
        }).ToList();
    }

    public async Task<bool> RemoveProductFromCartAsync(string token, int productId)
    {
        var userId = _jwtValidator.GetUserIdFromToken(token);
        if (userId == null) return false;

        var cart = await _cartRepo.GetCartByUserIdAsync(userId.Value);
        if (cart == null || string.IsNullOrEmpty(cart.JsonProduct)) return false;

        var idList = JsonSerializer.Deserialize<List<int>>(cart.JsonProduct) ?? new List<int>();
        if (!idList.Contains(productId)) return false;

        idList.Remove(productId);
        cart.JsonProduct = JsonSerializer.Serialize(idList);

        await _cartRepo.UpdateCartAsync(cart);
        return true;
    }

    public async Task<bool> ClearCartAsync(string token)
    {
        var userId = _jwtValidator.GetUserIdFromToken(token);
        if (userId == null) return false;

        var cart = await _cartRepo.GetCartByUserIdAsync(userId.Value);
        if (cart == null) return false;

        cart.JsonProduct = JsonSerializer.Serialize(new List<int>());
        await _cartRepo.UpdateCartAsync(cart);

        return true;
    }
}
