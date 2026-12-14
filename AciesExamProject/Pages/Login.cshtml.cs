using AciesExamProject.Models;
using AciesExamProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages {
    public class LoginModel : PageModel {

        private readonly ILoginService _loginService;

        public LoginModel(ILoginService loginService) {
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
