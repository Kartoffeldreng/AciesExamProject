using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class PalletViewModel {

        [Required(ErrorMessage = "Mangler højde")]
        [Range(1, 100000, ErrorMessage = "Højden skal være mellem 1 og 100.000")]
        public double Height { get; set; }

        [Required(ErrorMessage = "Mangler længde")]
        [Range(1, 100000, ErrorMessage = "Længden skal være mellem 1 og 100.000")]
        public double Length { get; set; }

        [Required(ErrorMessage = "Mangler bredde")]
        [Range(1, 10000, ErrorMessage = "Bredden skal være mellem 1 og 10.000")]
        public double Width { get; set; }

        [Required(ErrorMessage = "Mangler vægt")]
        [Range(0.1, 100000, ErrorMessage = "Vægten skal være mellem 0,1 og 10.000")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Mangler type")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Skal være mellem 1 og 100 tegn")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Mangler maks. højde")]
        [Range(1, 100000, ErrorMessage = "Maks. højden skal være mellem 1 og 100.000")]
        public double MaxHeight { get; set; }

        [Required(ErrorMessage = "Mangler maks. vægt")]
        [Range(1, 100000, ErrorMessage = "maks. vægten skal være mellem 1 og 100.000")]
        public double MaxWeight { get; set; }

        [Required(ErrorMessage = "Mangler overskydende længde")]
        [Range(1, 100000, ErrorMessage = "Overskydende længde skal være mellem 1 og 100.000")]
        public double ExcessLength { get; set; }

        [Required(ErrorMessage = "Er det en specialpalle?")]
        public bool? SpecialPallet { get; set; }

        [Required(ErrorMessage = "Mangler plads buffer")]
        [Range(1, 100000, ErrorMessage = "Plads buffer skal være mellem 1 og 100.000")]
        public double SpaceBuffer { get; set; }

        [Required(ErrorMessage = "Er pallen tilgængelig?")]
        public bool? Active { get; set; }

        //Foreign keys
        [Range(1, int.MaxValue, ErrorMessage = "PakkeplanId skal være over 1")]
        public int? PackagePlanId { get; set; }
    }
}
