using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class SettingsViewModel {

        [Required(ErrorMessage = "Mangler maks. lag")]
        [Range(1, 100, ErrorMessage = "Maks. lag skal være mellem 1 og 100")]
        public int MaxLayers { get; set; }

        [Required(ErrorMessage = "Mangler maks. pladser")]
        [Range(1, 100, ErrorMessage = "maks. pladser skal være mellem 1 og 100")]
        public int MaxSpaces { get; set; }

        [Required(ErrorMessage = "Mangler maks. vægt for rotering")]
        [Range(0.1, 10000, ErrorMessage = "Maks. vægt for rotering skal være mellem 0,1 og 10.000")]
        public double MaxRotatableWeight { get; set; }

        [Required(ErrorMessage = "Mangler højde/bredde faktor")]
        [Range(1, 100000, ErrorMessage = "højde/bredde faktor skal være mellem 1 og 100.000")]
        public double HeightWidthFactor { get; set; }

        [Required(ErrorMessage = "Mangler højde/bredde faktor for enkelt element")]
        [Range(1, 100000, ErrorMessage = "højde/bredde faktor for enkelt element skal være mellem 1 og 100.000")]
        public double HeightWidthFactorSingleElement { get; set; }

        [Required(ErrorMessage = "Mangler maks. stable højde")]
        [Range(1, 100000, ErrorMessage = "Maks. stable højde skal være mellem 1 og 100.000")]
        public double MaxStackingHeight { get; set; }

        [Required(ErrorMessage = "Mangler endestykkeplade")]
        [Range(1, 1000, ErrorMessage = "endestykkepladen skal være mellem 1 og 1.000")]
        public double EndPlateAddition { get; set; }

        [Required(ErrorMessage = "Mangler maks. vægt for stabelbart element")]
        [Range(1, 100000, ErrorMessage = "maks. vægt for stabelbart element skal være mellem 1 og 100.000")]
        public double MaxElementStackingWeight { get; set; }

        [Required(ErrorMessage = "Må et geometry element over max højde roteres?")]
        public bool? AllowRotateGeometryOverMaxHeight { get; set; }

        //Foreign keys
        [Range(1, int.MaxValue, ErrorMessage = "PakkeplanId skal være over 1")]
        public int? PackagePlanId { get; set; }
    }
}
