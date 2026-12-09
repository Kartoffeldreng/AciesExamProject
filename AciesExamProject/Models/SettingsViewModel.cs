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

        [Display(Name = "Højde/bredde faktor")]
        [Required(ErrorMessage = "Mangler højde/bredde faktor")]
        [Range(1, 100000, ErrorMessage = "højde/bredde faktor skal være mellem 1 og 100.000")]
        public double HeightWidthFactor { get; set; }

        [Display(Name = "Højde/bredde faktor for enkelt element")]
        [Required(ErrorMessage = "Mangler højde/bredde faktor for enkelt element")]
        [Range(1, 100000, ErrorMessage = "højde/bredde faktor for enkelt element skal være mellem 1 og 100.000")]
        public double HeightWidthFactorSingleElement { get; set; }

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

        [Display(Name = "Må rotere geometry som er over maks. højde")]
        [Required(ErrorMessage = "Må et geometry element over max højde roteres?")]
        public bool AllowRotateGeometryOverMaxHeight { get; set; }

        //Foreign keys
        [Display(Name = "Pakkeplans nr.")]
        [Range(1, int.MaxValue, ErrorMessage = "Pakkeplans nr. skal være over 1")]
        public int? PackagePlanId { get; set; }

        public Settings convertToEntity(bool includeId) {
            Settings settings = new() {
                MaxLayers = this.MaxLayers,
                MaxSpaces = this.MaxSpaces,
                MaxRotatableWeight = this.MaxRotatableWeight,
                HeightWidthFactor = this.HeightWidthFactor,
                HeightWidthFactorSingleElement = this.HeightWidthFactorSingleElement,
                MaxStackingHeight = this.MaxStackingHeight,
                EndPlateAddition = this.EndPlateAddition,
                MaxElementStackingWeight = this.MaxElementStackingWeight,
                AllowRotateGeometryOverMaxHeight = this.AllowRotateGeometryOverMaxHeight
            };
            
            if (includeId) {
                settings.Id = this.Id;
            }

            return settings;
        }
    }
}
