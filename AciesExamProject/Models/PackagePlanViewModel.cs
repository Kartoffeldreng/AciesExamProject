using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class PackagePlanViewModel {

        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }

        public bool Completed { get; set; }
    }
}
