using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class OrderViewModel {

        public int Id { get; set; }

        [Display(Name = "Oprettelsesdato")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Afsluttet")]
        public bool Completed { get; set; }

        //Foreigns keys
        [Display(Name = "Bruger nr.")]
        [Required(ErrorMessage = "Mangler brugerId")]
        public string UserId { get; set; }

        [Display(Name = "Pakkeplans nr.")]
        [Range(1, int.MaxValue, ErrorMessage = "pakkeplanId skal være over 0")]
        public int? PackagePlanId { get; set; }

        [Display(Name = "Gadeadresse")]
        [Required(ErrorMessage = "Gadeadresse skal udfyldes")]
        [StringLength(200)]
        public string? StreetAddress { get; set; }

        [Display(Name = "Postnummer")]
        [Required(ErrorMessage = "Postnummer skal udfyldes")]
        [StringLength(20)]
        public string? PostalCode { get; set; }

        [Display(Name = "By")]
        [Required(ErrorMessage = "By skal udfyldes")]
        [StringLength(100)]
        public string? CityName { get; set; }

        public Order convertToEntity(bool includeId) {
            Order order = new() {
                CreatedDate = this.CreatedDate,
                Completed = this.Completed,
                UserId = this.UserId,
                PackagePlanId = this.PackagePlanId,
                StreetAddress = this.StreetAddress,
                PostalCode = new PostalCode {
                    ZipCode = this.PostalCode ?? string.Empty,
                    CityName = this.CityName ?? string.Empty
                }
            };

            if (includeId) {
                order.Id = this.Id;
            }

            return order;
        }
    }   
}
