using AciesExamProject.Models;

namespace AciesExamProject.Services;

public interface IOptimizationAlgorithmService {
    PackagePlan CalculatePackagePlan(List<Order> orders, List<Pallet> pallets, Settings settings);
}