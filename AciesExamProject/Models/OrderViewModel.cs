using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class OrderViewModel {

        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }

        public bool Completed { get; set; }

        //Foreigns keys
        [Required(ErrorMessage = "Mangler brugerId")]
        [Range(1, int.MaxValue, ErrorMessage = "brugerId skal være over 0")]
        public string UserId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "pakkeplanId skal være over 0")]
        public int? PackagePlanId { get; set; }
    }   
}
