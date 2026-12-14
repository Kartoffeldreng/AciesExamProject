using AciesExamProject.Models;

namespace AciesExamProject.Services.Interfaces {
    public interface IElementService {

        Task<List<Element>> GetAll();

        Task<List<Element>> GetByOrderId(int orderId);

        Task<Element?> GetById(int? id);

        Task<Element> Create(Element element);

        Task<bool> Update(Element element);

        Task<bool> Delete(int id);
    }
}

