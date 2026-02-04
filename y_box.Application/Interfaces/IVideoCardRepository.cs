using y_box.Domain.Entities;
namespace y_box.Application.Interfaces;

public interface IVideoCardRepository
{
    Task<List<VideoCard>> GetAllAsync();
    Task<VideoCard> GetAsync(int id);
    Task DeleteByProductIdAsync(int productId);
    Task AddAsync(VideoCard videoCard);
}
