using AciesExamProject.Models;

namespace AciesExamProject.Services;

public interface ISettingsService {
    Task<List<Settings>> GetAll();

    Task<Settings?> GetById(int id);

    Task<Settings> Create(Settings settings);

    Task<bool> Update(Settings settings);

    Task<bool> Delete(int id);
}