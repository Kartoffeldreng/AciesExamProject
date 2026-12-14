using AciesExamProject.Models;

namespace AciesExamProject.Services;

public interface IPalletService {
    Task<List<Pallet>> GetAll();

    Task<List<Pallet>> GetActive();

    Task<Pallet?> GetById(int id);

    Task<Pallet> Create(Pallet pallet);

    Task<bool> Update(Pallet pallet);

    Task<bool> Delete(int id);
}