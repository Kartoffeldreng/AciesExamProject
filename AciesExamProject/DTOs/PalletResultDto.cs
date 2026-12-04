namespace AciesExamProject.DTOs {
    // Datakontrakt for visning af en anvendt palle i pakkeplanen
    public record PalletResultDto(
        int PalletId,
        string PalletType,
        double CurrentWeight,
        double MaxWeight,
        double CurrentHeight,
        double MaxHeight,
    
        IReadOnlyList<PlacedElementDto> PlacedElements
    );

}
