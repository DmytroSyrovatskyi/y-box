using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;
using y_box.Application.Interfaces;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories;

public class CaseRepository : ICaseRepository
{
    private readonly ApplicationDbContext _context;

    public CaseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Case>> GetAllAsync()
    {
        return _context.Case.ToListAsync();
    }

    public Task<Case?> GetAsync(int id)
    {
        return _context.Case.FirstOrDefaultAsync(x => x.IdProduct == id);
    }
    public async Task DeleteByProductIdAsync(int productId)
    {
        var item = await _context.Case.FirstOrDefaultAsync(x => x.IdProduct == productId);
        if (item != null)
        {
            _context.Case.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    public async Task AddAsync(Case newCase)
    {
        await _context.Case.AddAsync(newCase);
        await _context.SaveChangesAsync();
    }
}