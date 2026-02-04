using Microsoft.EntityFrameworkCore; // ДОДАЙТЕ ЦЕЙ РЯДОК
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    
    public async Task<Order> AddAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<List<Order>> GetAll() => await _context.Orders.ToListAsync();

    public async Task<Order?> GetById(int id) => 
        await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);

    public async Task Update(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
    }
}