using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;
using y_box.Application.Interfaces;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories;

public class MotherboardRepository : IMotherboardRepository
{
    private readonly ApplicationDbContext _context;

    public MotherboardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Motherboard>> GetAllAsync()
    {
        return _context.Motherboard.ToListAsync();
    }

    public Task<Motherboard?> GetAsync(int id)
    {
        return _context.Motherboard.FirstOrDefaultAsync(x => x.IdProduct == id);
    }
    public async Task DeleteByProductIdAsync(int productId)
    {
        var item = await _context.Motherboard.FirstOrDefaultAsync(x => x.IdProduct == productId);
        if (item != null)
        {
            _context.Motherboard.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    public async Task AddAsync(Motherboard motherboard)
    {
        await _context.Motherboard.AddAsync(motherboard);
        await _context.SaveChangesAsync();
    }
}