using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;
using y_box.Application.Interfaces;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories;

public class PersonalComputerRepository : IPersonalComputerRepository
{
    private readonly ApplicationDbContext _context;

    public PersonalComputerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<PC>> GetAllAsync()
    {
        return _context.PC.ToListAsync();
    }

    public Task<PC?> GetAsync(int id)
    {
        return _context.PC.FirstOrDefaultAsync(x => x.IdProduct == id);
    }
    public async Task DeleteByProductIdAsync(int productId)
    {
        var item = await _context.PC.FirstOrDefaultAsync(x => x.IdProduct == productId);
        if (item != null)
        {
            _context.PC.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    public async Task AddAsync(PC pc)
    {
        await _context.PC.AddAsync(pc);
        await _context.SaveChangesAsync();
    }

}