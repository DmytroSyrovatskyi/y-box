using y_box.Domain.Entities;

namespace y_box.Application.Interfaces;

public interface IProcessorRepository
{
    Task<List<Processor>> GetAllAsync();
    Task<Processor> GetAsync(int id);
    Task DeleteByProductIdAsync(int productId);
    Task AddAsync(Processor processor);
}