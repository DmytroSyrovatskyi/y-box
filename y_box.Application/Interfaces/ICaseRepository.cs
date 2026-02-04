using y_box.Domain.Entities;

namespace y_box.Application.Interfaces;

public interface ICaseRepository
{
    Task<List<Case>> GetAllAsync();
    Task<Case> GetAsync(int id);
    Task DeleteByProductIdAsync(int productId);
    Task AddAsync(Case newCase);
}