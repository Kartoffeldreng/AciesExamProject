using AciesExamProject.Models;
using AciesExamProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AciesExamProject.Pages {
    public class LoginModel : PageModel {

        private readonly LoginService _loginService;

        public LoginModel(LoginService loginService) {
            _loginService = loginService;
        }

        [BindProperty]
        public LoginViewModel Login { get; set; } = new();

        public void OnGet() {}

        public async Task<IActionResult> OnPostAsync() {
            if(!ModelState.IsValid) {
                return Page();
            }

            bool success = await _loginService.Login(
                Login.Email,
                Login.Password
                );

            if (!success) {
                ModelState.AddModelError("", "Forkert loginoplysninger");
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}
