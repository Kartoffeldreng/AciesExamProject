using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class SettingsViewModel {

        public int Id { get; set; }

        [Display(Name = "Maks. lag")]
        [Required(ErrorMessage = "Mangler maks. lag")]
        [Range(1, 100, ErrorMessage = "Maks. lag skal være mellem 1 og 100")]
        public int MaxLayers { get; set; }

        [Display(Name = "Maks. pladser")]
        [Required(ErrorMessage = "Mangler maks. pladser")]
        [Range(1, 100, ErrorMessage = "maks. pladser skal være mellem 1 og 100")]
        public int MaxSpaces { get; set; }

        [Display(Name = "Maks. vægt for rotering(kg)")]
        [Required(ErrorMessage = "Mangler maks. vægt for rotering")]
        [Range(0.1, 10000, ErrorMessage = "Maks. vægt for rotering skal være mellem 0,1 og 10.000")]
        public double MaxRotatableWeight { get; set; }

        [Display(Name = "Maks. stable højde(cm)")]
        [Required(ErrorMessage = "Mangler maks. stable højde")]
        [Range(1, 100000, ErrorMessage = "Maks. stable højde skal være mellem 1 og 100.000")]
        public double MaxStackingHeight { get; set; }

        [Display(Name = "Endestykkeplade længde (cm)")]
        [Required(ErrorMessage = "Mangler endestykkeplade")]
        [Range(1, 1000, ErrorMessage = "endestykkepladen skal være mellem 1 og 1.000")]
        public double EndPlateAddition { get; set; }

        [Display(Name = "Maks. vægt for stabelbart element(kg)")]
        [Required(ErrorMessage = "Mangler maks. vægt for stabelbart element")]
        [Range(1, 100000, ErrorMessage = "maks. vægt for stabelbart element skal være mellem 1 og 100.000")]
        public double MaxElementStackingWeight { get; set; }

        //Foreign keys
        [Display(Name = "Pakkeplans nr.")]
        [Range(1, int.MaxValue, ErrorMessage = "Pakkeplans nr. skal være over 1")]
        public int? PackagePlanId { get; set; }

        public Settings convertToEntity(bool includeId) {
            Settings settings = new() {
                MaxLayers = this.MaxLayers,
                MaxSpaces = this.MaxSpaces,
                MaxRotatableWeight = this.MaxRotatableWeight,
                MaxStackingHeight = this.MaxStackingHeight,
                EndPlateAddition = this.EndPlateAddition,
                MaxElementStackingWeight = this.MaxElementStackingWeight
            };
            
            if (includeId) {
                settings.Id = this.Id;
            }

            return settings;
        }
    }
}
