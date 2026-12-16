namespace AciesExamProject.DTOs;

public record OrderImportRowDto(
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
