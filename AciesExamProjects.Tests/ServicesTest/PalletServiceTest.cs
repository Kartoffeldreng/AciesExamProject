
using AciesExamProject.Models;
using AciesExamProject.Services;
using Moq;
using Xunit;

namespace AciesExamProject.Tests.ServicesTest;

public class PalletServiceMockTest {
    [Fact]
    public async Task GetAll() {
        // Arrange
        var pallets = new List<Pallet>
        {
            new Pallet { Id = 1 },
            new Pallet { Id = 2 }
        };

        var mock = new Mock<IPalletService>();
        mock.Setup(s => s.GetAll()).ReturnsAsync(pallets);

        // Act
        var result = await mock.Object.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetActive() {
        // Arrange
        var pallets = new List<Pallet>
        {
            new Pallet { Id = 1 }
        };

        var mock = new Mock<IPalletService>();
        mock.Setup(s => s.GetActive()).ReturnsAsync(pallets);

        // Act
        var result = await mock.Object.GetActive();

        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task GetById() {
        // Arrange
        var pallet = new Pallet { Id = 1 };

        var mock = new Mock<IPalletService>();
        mock.Setup(s => s.GetById(1)).ReturnsAsync(pallet);

        // Act
        var result = await mock.Object.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task GetByIdNotFound() {
        // Arrange
        var mock = new Mock<IPalletService>();
        mock.Setup(s => s.GetById(99)).ReturnsAsync((Pallet?)null);

        // Act
        var result = await mock.Object.GetById(99);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task Create() {
        // Arrange
        var pallet = new Pallet { Id = 1 };

        var mock = new Mock<IPalletService>();
        mock.Setup(s => s.Create(pallet)).ReturnsAsync(pallet);

        // Act
        var result = await mock.Object.Create(pallet);

        // Assert
        Assert.Equal(pallet, result);
    }

    [Fact]
    public async Task Update() {
        // Arrange
        var pallet = new Pallet { Id = 1 };

        var mock = new Mock<IPalletService>();
        mock.Setup(s => s.Update(pallet)).ReturnsAsync(true);

        // Act
        var result = await mock.Object.Update(pallet);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task Delete() {
        // Arrange
        var mock = new Mock<IPalletService>();
        mock.Setup(s => s.Delete(1)).ReturnsAsync(true);

        // Act
        var result = await mock.Object.Delete(1);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task DeleteNotFound() {
        // Arrange
        var mock = new Mock<IPalletService>();
        mock.Setup(s => s.Delete(99)).ReturnsAsync(false);

        // Act
        var result = await mock.Object.Delete(99);

        // Assert
        Assert.False(result);
    }
}
