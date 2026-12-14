using Microsoft.AspNetCore.Identity;

namespace AciesExamProject.Services.Interfaces {
    public class LoginService {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public LoginService(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager) {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<bool> Login (string email, string password) {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null) {
                return false;
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                password,
                false,
                false
                );

            return result.Succeeded;
        }

        public async Task Logout() {
            await _signInManager.SignOutAsync();
        }
    }
}
