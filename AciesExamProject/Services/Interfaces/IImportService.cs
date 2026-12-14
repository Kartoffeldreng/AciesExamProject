using AciesExamProject.Models;

namespace AciesExamProject.Services.Interfaces;

public interface IImportService {

    Task<List<Order>> ImportFromCsv(Stream csvStream, string userId);
}