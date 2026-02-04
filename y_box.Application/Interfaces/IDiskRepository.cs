using y_box.Domain.Entities;

namespace y_box.Application.Interfaces;

public interface IDiskRepository
{
    Task<List<Disk>> GetAllAsync();
    Task<Disk> GetAsync(int id);
    Task DeleteByProductIdAsync(int productId);
    Task AddAsync(Disk disk);
}