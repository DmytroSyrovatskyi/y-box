using y_box.Domain.Entities;
namespace y_box.Application.Interfaces;

public interface IPersonalComputerRepository
{
    Task<List<PC>> GetAllAsync();
    Task<PC> GetAsync(int id);
    Task DeleteByProductIdAsync(int productId);
    Task AddAsync(PC pc);
}