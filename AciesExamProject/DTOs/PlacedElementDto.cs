namespace AciesExamProject.DTOs {
    // Datakontrakt for visning af et placeret element og dets nummer på pallen
    public record PlacedElementDto(
        int ElementId,
        int OrderId,
        string Brand,
        int BatchNumber,
    
        int? SlotNo,
        double Length,
        double Width,
        double Height,
        double Weight,
    
        bool IsRotated
    );

}
