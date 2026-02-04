using y_box.Domain.Entities;

namespace y_box.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order order);
    Task<List<Order>> GetAll();
    Task<Order?> GetById(int id);
    Task Update(Order order);
}