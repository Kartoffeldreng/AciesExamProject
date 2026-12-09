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

        public Order convertToEntity(bool includeId) {
            Order order = new() {
                CreatedDate = this.CreatedDate,
                Completed = this.Completed,
                UserId = this.UserId,
                PackagePlanId = this.PackagePlanId
            };

            if (includeId) {
                order.Id = this.Id;
            }

            return order;
        }
    }   
}
