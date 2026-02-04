using y_box.Domain.Entities;

namespace y_box.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User> GetByIdAsync(int id);
    Task<List<Order>> GetOrdersByUserIdAsync(int userId);
    Task AddAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<User> DeleteAsync(int id);
}