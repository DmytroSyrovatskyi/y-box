using y_box.Domain.Entities;

namespace y_box.Application.Interfaces;

public interface IRAMRepository
{
    Task<List<RAM>> GetAllAsync();
    Task<RAM> GetAsync(int id);
    Task DeleteByProductIdAsync(int productId);
    Task AddAsync(RAM ram);
}