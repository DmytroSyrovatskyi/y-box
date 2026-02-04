using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;
using y_box.Application.Interfaces;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories;

public class CoolingRepository : ICoolingRepository
{
    private readonly ApplicationDbContext _context;

    public CoolingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Cooling>> GetAllAsync()
    {
        return _context.Cooling.ToListAsync();
    }

    public Task<Cooling?> GetAsync(int id)
    {
        return _context.Cooling.FirstOrDefaultAsync(x => x.IdProduct == id);
    }
    public async Task DeleteByProductIdAsync(int productId)
    {
        var item = await _context.Cooling.FirstOrDefaultAsync(x => x.IdProduct == productId);
        if (item != null)
        {
            _context.Cooling.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    public async Task AddAsync(Cooling cooling)
    {
        await _context.Cooling.AddAsync(cooling);
        await _context.SaveChangesAsync();
    }
}