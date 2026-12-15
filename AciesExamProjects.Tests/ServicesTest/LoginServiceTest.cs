
using AciesExamProject.Services.Interfaces;
using Moq;
using Xunit;

namespace AciesExamProjects.Tests.ServicesTest;

public class LoginServiceMockTest {
    [Fact]
    public async Task LoginReturnsTrueWhenCorrect() {
        // Arrange
        var mockService = new Mock<ILoginService>();

        var email = "test@test.dk";
        var password = "Test1234";

        mockService
            .Setup(s => s.Login(email, password))
            .ReturnsAsync(true);

        // Act
        var result = await mockService.Object.Login(email, password);

        // Assert
        Assert.True(result);

        mockService.Verify(
            s => s.Login(email, password),
            Times.Once);
    }

    [Fact]
    public async Task LoginReturnsFalseWhenIncorrect() {
        // Arrange
        var mockService = new Mock<ILoginService>();

        var email = "test@test.dk";
        var password = "WrongPassword";

        mockService
            .Setup(s => s.Login(email, password))
            .ReturnsAsync(false);

        // Act
        var result = await mockService.Object.Login(email, password);

        // Assert
        Assert.False(result);

        mockService.Verify(
            s => s.Login(email, password),
            Times.Once);
    }

    [Fact]
    public async Task LogoutCallsLogoutOnce() {
        // Arrange
        var mockService = new Mock<ILoginService>();

        // Act
        await mockService.Object.Logout();

        // Assert
        mockService.Verify(
            s => s.Logout(),
            Times.Once);
    }
}
