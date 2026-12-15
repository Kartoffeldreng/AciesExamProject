using AciesExamProject.Models;

namespace AciesExamProject.Services.Interfaces;

public interface IImportService {

    Task<Order> ImportFromCsv(Stream csvStream, string userId);
}