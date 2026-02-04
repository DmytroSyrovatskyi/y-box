using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;
using y_box.Application.Interfaces;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories;

public class ChargerRepository : IChargerRepository
{
    private readonly ApplicationDbContext _context;

    public ChargerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Charger>> GetAllAsync()
    {
        return _context.Charger.ToListAsync();
    }

    public Task<Charger?> GetAsync(int id)
    {
        return _context.Charger.FirstOrDefaultAsync(x => x.IdProduct == id);
    }
    public async Task DeleteByProductIdAsync(int productId)
    {
        var item = await _context.Charger.FirstOrDefaultAsync(x => x.IdProduct == productId);
        if (item != null)
        {
            _context.Charger.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    public async Task AddAsync(Charger charger)
    {
        await _context.Charger.AddAsync(charger);
        await _context.SaveChangesAsync();
    }
}