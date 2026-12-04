namespace AciesExamProject.DTOs {
    // Datakontrakt for visning den samlede pakkeplan i UI
    public record PackingPlanResultDto(
        int PackagePlanId,
        DateTime CreatedDate,
        bool Completed,
        IReadOnlyList<int> OrderIds,
        IReadOnlyList<PalletResultDto> Pallets,
        double TotalUtilizationPercentage,
        int TotalPalletsUsed
    );

}
