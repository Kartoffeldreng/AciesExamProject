using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class PalletViewModel {

        public int Id { get; set; }

        [Display(Name = "Højde(cm)")]
        [Required(ErrorMessage = "Mangler højde")]
        [Range(1, 100000, ErrorMessage = "Højden skal være mellem 1 og 100.000")]
        public double Height { get; set; }

        [Display(Name = "Længde(cm)")]
        [Required(ErrorMessage = "Mangler længde")]
        [Range(1, 100000, ErrorMessage = "Længden skal være mellem 1 og 100.000")]
        public double Length { get; set; }

        [Display(Name = "Bredde(cm)")]
        [Required(ErrorMessage = "Mangler bredde")]
        [Range(1, 10000, ErrorMessage = "Bredden skal være mellem 1 og 10.000")]
        public double Width { get; set; }

        [Display(Name = "Vægt(kg)")]
        [Required(ErrorMessage = "Mangler vægt")]
        [Range(0.1, 100000, ErrorMessage = "Vægten skal være mellem 0,1 og 10.000")]
        public double Weight { get; set; }

        [Display(Name = "Type")]
        [Required(ErrorMessage = "Mangler type")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Skal være mellem 1 og 100 tegn")]
        public string Type { get; set; }

        [Display(Name = "Maks. højde(cm)")]
        [Required(ErrorMessage = "Mangler maks. højde")]
        [Range(1, 100000, ErrorMessage = "Maks. højden skal være mellem 1 og 100.000")]
        public double MaxHeight { get; set; }

        [Display(Name = "Maks. vægt(kg)")]
        [Required(ErrorMessage = "Mangler maks. vægt")]
        [Range(1, 100000, ErrorMessage = "maks. vægten skal være mellem 1 og 100.000")]
        public double MaxWeight { get; set; }

        [Display(Name = "Overskydende længde(cm)")]
        [Required(ErrorMessage = "Mangler overskydende længde")]
        [Range(1, 100000, ErrorMessage = "Overskydende længde skal være mellem 1 og 100.000")]
        public double ExcessLength { get; set; }

        [Display(Name = "Specialpalle")]
        [Required(ErrorMessage = "Er det en specialpalle?")]
        public bool SpecialPallet { get; set; }

        [Display(Name = "Plads buffer(cm)")]
        [Required(ErrorMessage = "Mangler plads buffer")]
        [Range(1, 1000, ErrorMessage = "Plads buffer skal være mellem 1 og 1.000")]
        public double SpaceBuffer { get; set; }

        [Display(Name = "Tilgængelig")]
        [Required(ErrorMessage = "Er pallen tilgængelig?")]
        public bool Active { get; set; }

        //Foreign keys
        [Display(Name = "Pakkeplans nr.")]
        [Range(1, int.MaxValue, ErrorMessage = "Pakkeplans nr. skal være over 1")]
        public int? PackagePlanId { get; set; }

        public Pallet convertToEntity(bool includeId) {
            Pallet pallet = new() {
                Height = this.Height,
                Length = this.Length,
                Width = this.Width,
                Weight = this.Weight,
                Type = this.Type,
                MaxHeight = this.MaxHeight,
                MaxWeight = this.MaxWeight,
                ExcessLength = this.ExcessLength,
                SpecialPallet = this.SpecialPallet,
                SpaceBuffer = this.SpaceBuffer,
                Active = this.Active,
                PackagePlanId = this.PackagePlanId
            };

            if (includeId) {
                pallet.Id = this.Id;
            }

            return pallet;
        }
    }
}
