using AciesExamProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AciesExamProject.Pages;

public class LogoutModel : PageModel {
    private readonly ILoginService _loginService;

    public LogoutModel(ILoginService loginService) {
        _loginService = loginService;
    }

    public async Task<IActionResult> OnPostAsync() {
        await _loginService.Logout();

        return RedirectToPage("/Index");
    }
}