namespace AciesExamProject.DTOs {
    // Datakontrakt for indlæsning én row fra ordrefil 
    public record OrderImportRowDto(
        string DeliveryAddress,
        double Height,
        double Width,
        double Length,
        double Weight,
        bool Rotatable,
        bool SpecialElement,
        string PalletType,
        int BatchNumber,
        bool IsGeometry,
        string Brand
    );
}
