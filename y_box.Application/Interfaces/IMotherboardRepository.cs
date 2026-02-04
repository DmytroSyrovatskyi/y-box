using y_box.Domain.Entities;
namespace y_box.Application.Interfaces;

public interface IMotherboardRepository
{
    Task<List<Motherboard>> GetAllAsync();
    Task<Motherboard> GetAsync(int id);
    Task DeleteByProductIdAsync(int productId);
    Task AddAsync(Motherboard motherboard);
}