using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;
using y_box.Application.Interfaces;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories;

public class ProcessorRepository : IProcessorRepository
{
    private readonly ApplicationDbContext _context;

    public ProcessorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Processor>> GetAllAsync()
    {
        return _context.Processor.ToListAsync();
    }

    public Task<Processor?> GetAsync(int id)
    {
        return _context.Processor.FirstOrDefaultAsync(x => x.IdProduct == id);
    }
    public async Task DeleteByProductIdAsync(int productId)
    {
        var item = await _context.Processor.FirstOrDefaultAsync(x => x.IdProduct == productId);
        if (item != null)
        {
            _context.Processor.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    public async Task AddAsync(Processor processor)
    {
        await _context.Processor.AddAsync(processor);
        await _context.SaveChangesAsync();
    }
}