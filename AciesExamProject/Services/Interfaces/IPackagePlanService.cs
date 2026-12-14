using AciesExamProject.DTOs;
using AciesExamProject.Models;

namespace AciesExamProject.Services.Interfaces;

public interface IPackagePlanService {
    Task<List<PackagePlan>> GetAllPlans();

    Task<PackagePlan?> GetPlanById(int planId);

    Task<PackingPlanResultDto> GenerateAndSavePlan(
        List<int> orderIds,
        int? settingsId = null);

    Task<PackingPlanResultDto?> GetPlanResult(int planId);

    Task<bool> UpdatePlan(PackagePlan plan);

    Task<bool> SetCompleted(int planId, bool completed);

    Task<bool> DeletePlan(int planId);
}