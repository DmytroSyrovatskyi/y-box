using y_box.Domain.Entities;
namespace y_box.Application.Interfaces;

public interface ICoolingRepository
{
    Task<List<Cooling>> GetAllAsync();
    Task<Cooling> GetAsync(int id);
    Task DeleteByProductIdAsync(int productId);
    Task AddAsync(Cooling cooling);
}