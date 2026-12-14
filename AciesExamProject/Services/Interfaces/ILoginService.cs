namespace AciesExamProject.Services.Interfaces;

public interface ILoginService {
    Task<bool> Login(string email, string password);

    Task Logout();
}