using System.ComponentModel.DataAnnotations;

namespace AciesExamProject.Models {
    public class LoginViewModel {

        [Required(ErrorMessage = "Du mangler at indtaste Email")]
        [EmailAddress(ErrorMessage = "Ugyldig Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Du mangler at indtaste password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}