using Microsoft.EntityFrameworkCore;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories;

public class CartRepository:ICartRepository
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtValidator _jwtValidator;

    public CartRepository(ApplicationDbContext context, IJwtValidator jwtValidator)
    {
        _context = context;
        _jwtValidator = jwtValidator;
    }
    public async Task<Cart?> GetCartByUserIdAsync(int userId)
    {
        return await _context.Cart
            .FirstOrDefaultAsync(u => u.IdUser == userId);
    }

    public async Task CreateCartAsync(Cart cart)
    {
        
        await _context.Cart.AddAsync(cart);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCartAsync(Cart cart)
    {
        _context.Cart.Update(cart);
        await _context.SaveChangesAsync();
    }
}