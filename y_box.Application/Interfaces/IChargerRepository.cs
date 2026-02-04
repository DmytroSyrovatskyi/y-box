using y_box.Domain.Entities;
namespace y_box.Application.Interfaces;

public interface IChargerRepository
{
    
    Task<List<Charger>> GetAllAsync();
    Task<Charger> GetAsync(int id);
    Task DeleteByProductIdAsync(int productId);
    Task AddAsync(Charger charger);
}