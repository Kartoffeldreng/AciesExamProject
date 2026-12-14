using AciesExamProject.Models;

namespace AciesExamProject.Services;

public interface IOrderService {
    Task<List<Order>> GetAll();

    Task<Order?> GetById(int id);

    Task<Order> Create(Order order);

    Task<bool> Update(Order order);

    Task<bool> Delete(int id);
}