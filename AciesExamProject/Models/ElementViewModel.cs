using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class ElementViewModel {

        public int Id { get; set; }

        [Display(Name = "Højde (cm)")]
        [Required(ErrorMessage = "Mangler højde")]
        [Range(1, 100000, ErrorMessage = "Højden skal være mellem 1 og 100.000")]
        public double Height { get; set; }

        [Display(Name = "Bredde (cm)")]
        [Required(ErrorMessage = "Mangler bredde")]
        [Range(1, 10000, ErrorMessage = "Bredden skal være mellem 1 og 10.000")]
        public double Width { get; set; }

        [Display(Name = "Længde (cm)")]
        [Required(ErrorMessage = "Mangler længde")]
        [Range(1, 100000, ErrorMessage = "Længden skal være mellem 1 og 100.000")]
        public double Length { get; set; }

        [Display(Name = "Vægt (kg)")]
        [Required(ErrorMessage = "Mangler vægt")]
        [Range(0.1, 10000, ErrorMessage = "Vægten skal være mellem 0.1 og 10.000")]
        public double Weight { get; set; }

        [Display(Name = "Roterbar")]
        [Required(ErrorMessage = "Må den roteres?")]
        public bool Rotatable { get; set; }

        [Display(Name = "Specialelement")]
        [Required(ErrorMessage = "Er det et specialelement?")]
        public bool SpecialElement { get; set; }

        [Display(Name = "Palletype")]
        [Required(ErrorMessage = "Mangler palletype")]
        [StringLength(100, MinimumLength = 1, ErrorMessage ="Skal være mellem 1 og 100 tegn")]
        public string PalletType { get; set; }

        [Display(Name = "Batch nr.")]
        [Required(ErrorMessage = "Mangler batchnr")]
        [Range(1, int.MaxValue, ErrorMessage = "Batchnr skal være over 0")]
        public int BatchNumber { get; set; }

        [Display(Name = "Geometrisk")]
        [Required(ErrorMessage = "er elementet andet end rektanglet?")]
        public bool IsGeometry { get; set; }

        [Display(Name = "Brand")]
        [Required(ErrorMessage = "Mangler elementets brand")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Skal være mellem 1 og 100 tegn")]
        public string Brand { get; set; }

        [Display(Name = "Placeringsnr")]
        [Range(1, 100, ErrorMessage = "Placeringsnr skal være mellem 1 og 100")]
        public int? SlotNumber { get; set; }

        //Foreign keys
        [Display(Name = "Palle nr.")]
        [Range(1, int.MaxValue, ErrorMessage = "PalletId skal være over 0")]
        public int? PalletId { get; set; }

        [Display(Name = "Ordre nr.")]
        [Required(ErrorMessage = "Mangler ordreId")]
        [Range(1, int.MaxValue, ErrorMessage = "OrdreId skal være over 0")]
        public int OrderId { get; set; }

        public Element convertToEntity (bool includeId) {
            Element element = new() {
                Height = this.Height,
                Width = this.Width,
                Length = this.Length,
                Weight = this.Weight,
                Rotatable = this.Rotatable,
                SpecialElement = this.SpecialElement,
                PalletType = this.PalletType,
                BatchNumber = this.BatchNumber,
                IsGeometry = this.IsGeometry,
                Brand = this.Brand,
                SlotNumber = this.SlotNumber,
                //Foreign keys
                PalletId = this.PalletId,
                OrderId = this.OrderId,
            };

            if (includeId) {
                element.Id = this.Id;
            }
            return element;
        }

        
    }
}