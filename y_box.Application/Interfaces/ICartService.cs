using y_box.Application.Common.DTOs;
using y_box.Domain.Entities;

namespace y_box.Application.Interfaces;

public interface ICartService
{
    Task<Cart> GetCartByUserIdAsync(int userId);
    Task<List<BaseProductDto>> GetProductsInUserCartAsync(string token);
    Task<bool> RemoveProductFromCartAsync(string token, int productId);
    Task<bool> ClearCartAsync(string token);
}