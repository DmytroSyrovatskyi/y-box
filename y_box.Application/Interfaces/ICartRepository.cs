using y_box.Domain.Entities;

namespace y_box.Application.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetCartByUserIdAsync(int userId);
    Task CreateCartAsync(Cart cart);
    Task UpdateCartAsync(Cart cart);
}