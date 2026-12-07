using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class ElementViewModel {

        [Required(ErrorMessage = "Mangler højde")]
        [Range(1, 100000, ErrorMessage = "Højden skal være mellem 1 og 100.000")]
        public double Height { get; set; }

        [Required(ErrorMessage = "Mangler bredde")]
        [Range(1, 10000, ErrorMessage = "Bredden skal være mellem 1 og 10.000")]
        public double Width { get; set; }

        [Required(ErrorMessage = "Mangler længde")]
        [Range(1, 100000, ErrorMessage = "Længden skal være mellem 1 og 100.000")]
        public double Length { get; set; }

        [Required(ErrorMessage = "Mangler vægt")]
        [Range(0.1, 10000, ErrorMessage = "Vægten skal være mellem 0.1 og 10.000")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Må den roteres?")]
        public bool? Rotatable { get; set; }

        [Required(ErrorMessage = "Er det et specialelement?")]
        public bool? SpecialElement { get; set; }

        [Required(ErrorMessage = "Mangler palletype")]
        [StringLength(100, MinimumLength = 1, ErrorMessage ="Skal være mellem 1 og 100 tegn")]
        public string PalletType { get; set; }

        [Required(ErrorMessage = "Mangler batchnr")]
        [Range(1, int.MaxValue, ErrorMessage = "Batchnr skal være over 0")]
        public int BatchNumber { get; set; }

        [Required(ErrorMessage = "er elementet andet end rektanglet?")]
        public bool? IsGeometry { get; set; }

        [Required(ErrorMessage = "Mangler elementets brand")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Skal være mellem 1 og 100 tegn")]
        public string Brand { get; set; }

        [Range(1, 100, ErrorMessage = "Placeringsnr skal være mellem 1 og 100")]
        public int? SlotNumber { get; set; }

        //Foreign keys
        [Range(1, int.MaxValue, ErrorMessage = "PalletId skal være over 0")]
        public int? PalletId { get; set; }

        [Required(ErrorMessage = "Mangler ordreId")]
        [Range(1, int.MaxValue, ErrorMessage = "OrdreId skal være over 0")]
        public int OrderId { get; set; }
    }
}