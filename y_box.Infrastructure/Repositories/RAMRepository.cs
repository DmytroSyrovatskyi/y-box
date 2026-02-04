using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;
using y_box.Application.Interfaces;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories;

public class RAMRepository : IRAMRepository
{
    private readonly ApplicationDbContext _context;

    public RAMRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<RAM>> GetAllAsync()
    {
        return _context.RAM.ToListAsync();
    }

    public Task<RAM?> GetAsync(int id)
    {
        return _context.RAM.FirstOrDefaultAsync(x => x.IdProduct == id);
    }
    public async Task DeleteByProductIdAsync(int productId)
    {
        var item = await _context.RAM.FirstOrDefaultAsync(x => x.IdProduct == productId);
        if (item != null)
        {
            _context.RAM.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    public async Task AddAsync(RAM ram)
    {
        await _context.RAM.AddAsync(ram);
        await _context.SaveChangesAsync();
    }
}