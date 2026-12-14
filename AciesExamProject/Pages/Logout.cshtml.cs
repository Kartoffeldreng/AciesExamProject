using AciesExamProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AciesExamProject.Pages;

public class LogoutModel : PageModel {
    private readonly LoginService _loginService;

    public LogoutModel(LoginService loginService) {
        _loginService = loginService;
    }

    public async Task<IActionResult> OnPostAsync() {
        await _loginService.Logout();

        return RedirectToPage("/Index");
    }
}