
using AciesExamProject.Models;
using AciesExamProject.Services;
using Moq;
using Xunit;

namespace AciesExamProject.Tests.ServicesTest;

public class SettingsServiceMockTest {
    [Fact]
    public async Task GetAll() {
        // Arrange
        var settingsList = new List<Settings>
        {
            new Settings { Id = 1 },
            new Settings { Id = 2 }
        };

        var mock = new Mock<ISettingsService>();
        mock.Setup(s => s.GetAll()).ReturnsAsync(settingsList);

        // Act
        var result = await mock.Object.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetById() {
        // Arrange
        var settings = new Settings { Id = 1 };

        var mock = new Mock<ISettingsService>();
        mock.Setup(s => s.GetById(1)).ReturnsAsync(settings);

        // Act
        var result = await mock.Object.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task GetByIdNotFound() {
        // Arrange
        var mock = new Mock<ISettingsService>();
        mock.Setup(s => s.GetById(99)).ReturnsAsync((Settings?)null);

        // Act
        var result = await mock.Object.GetById(99);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task Create() {
        // Arrange
        var settings = new Settings { Id = 1 };

        var mock = new Mock<ISettingsService>();
        mock.Setup(s => s.Create(settings)).ReturnsAsync(settings);

        // Act
        var result = await mock.Object.Create(settings);

        // Assert
        Assert.Equal(settings, result);
    }

    [Fact]
    public async Task Update() {
        // Arrange
        var settings = new Settings { Id = 1 };

        var mock = new Mock<ISettingsService>();
        mock.Setup(s => s.Update(settings)).ReturnsAsync(true);

        // Act
        var result = await mock.Object.Update(settings);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task Delete() {
        // Arrange
        var mock = new Mock<ISettingsService>();
        mock.Setup(s => s.Delete(1)).ReturnsAsync(true);

        // Act
        var result = await mock.Object.Delete(1);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task DeleteNotFound() {
        // Arrange
        var mock = new Mock<ISettingsService>();
        mock.Setup(s => s.Delete(99)).ReturnsAsync(false);

        // Act
        var result = await mock.Object.Delete(99);

        // Assert
        Assert.False(result);
    }
}
