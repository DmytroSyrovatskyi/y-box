using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;
using y_box.Application.Interfaces;
using y_box.Infrastructure.Persistence;


namespace y_box.Infrastructure.Repositories;

public class VideoCardRepository: IVideoCardRepository
{
    private readonly ApplicationDbContext _context;

    public VideoCardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<VideoCard>> GetAllAsync()  
    {
        return _context.VideoCard.ToListAsync();
    }

    public Task<VideoCard?> GetAsync(int id)
    {
        return _context.VideoCard.FirstOrDefaultAsync(x => x.IdProduct == id);
    }
    public async Task DeleteByProductIdAsync(int productId)
    {
        var item = await _context.VideoCard.FirstOrDefaultAsync(x => x.IdProduct == productId);
        if (item != null)
        {
            _context.VideoCard.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    public async Task AddAsync(VideoCard videoCard)
    {
        await _context.VideoCard.AddAsync(videoCard);
        await _context.SaveChangesAsync();
    }
}