using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class PackagePlanViewModel {

        public int Id { get; set; }

        [Display(Name = "Oprettelsesdato")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Afsluttet")]
        public bool Completed { get; set; }

        public PackagePlan convertToEntity (bool includeId) {
            PackagePlan packagePlan = new() {
                CreatedDate = this.CreatedDate,
                Completed = this.Completed
            };

            if (includeId) {
                packagePlan.Id = this.Id;
            }

            return packagePlan;
        }
    }
}
