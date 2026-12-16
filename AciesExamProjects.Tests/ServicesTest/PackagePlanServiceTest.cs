
using AciesExamProject.DTOs;
using AciesExamProject.Models;
using AciesExamProject.Services.Interfaces;
using Moq;
using Xunit;

namespace AciesExamProject.Tests.ServicesTest;

public class PackagePlanServiceMockTest {
    [Fact]
    public async Task GetAllPlans() {
        // Arrange
        var plans = new List<PackagePlan>
        {
            new PackagePlan { Id = 1 },
            new PackagePlan { Id = 2 }
        };

        var mock = new Mock<IPackagePlanService>();
        mock.Setup(s => s.GetAllPlans()).ReturnsAsync(plans);

        // Act
        var result = await mock.Object.GetAllPlans();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetPlanById() {
        // Arrange
        var plan = new PackagePlan { Id = 1 };

        var mock = new Mock<IPackagePlanService>();
        mock.Setup(s => s.GetPlanById(1)).ReturnsAsync(plan);

        // Act
        var result = await mock.Object.GetPlanById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task GetPlanNotFound() {
        // Arrange
        var mock = new Mock<IPackagePlanService>();
        mock.Setup(s => s.GetPlanById(99)).ReturnsAsync((PackagePlan?)null);

        // Act
        var result = await mock.Object.GetPlanById(99);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GenerateAndSavePlan() {
        // Arrange
        var orderIds = new List<int> { 1, 2 };

        var planResult = new PackingPlanResultDto(
            1,
            DateTime.Now,
            false,
            new List<int> { 1, 2 },
            new List<PalletResultDto>(),
            75.0,
            2
        );

        var mock = new Mock<IPackagePlanService>();
        mock.Setup(s => s.GenerateAndSavePlan(orderIds, It.IsAny<Settings>()))
            .ReturnsAsync(planResult);

        // Act
        var result = await mock.Object.GenerateAndSavePlan(orderIds, new Settings());

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetPlanResult() {
        // Arrange
        var planResult = new PackingPlanResultDto(
            1,
            DateTime.Now,
            false,
            new List<int> { 1, 2 },
            new List<PalletResultDto>(),
            75.0,
            2
        );

        var mock = new Mock<IPackagePlanService>();
        mock.Setup(s => s.GetPlanResult(1)).ReturnsAsync(planResult);

        // Act
        var result = await mock.Object.GetPlanResult(1);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetPlanResultNotFound() {
        // Arrange
        var mock = new Mock<IPackagePlanService>();
        mock.Setup(s => s.GetPlanResult(99))
            .ReturnsAsync((PackingPlanResultDto?)null);

        // Act
        var result = await mock.Object.GetPlanResult(99);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdatePlan() {
        // Arrange
        var plan = new PackagePlan { Id = 1 };

        var mock = new Mock<IPackagePlanService>();
        mock.Setup(s => s.UpdatePlan(plan)).ReturnsAsync(true);

        // Act
        var result = await mock.Object.UpdatePlan(plan);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task SetCompleted() {
        // Arrange
        var mock = new Mock<IPackagePlanService>();
        mock.Setup(s => s.SetCompleted(1, true)).ReturnsAsync(true);

        // Act
        var result = await mock.Object.SetCompleted(1, true);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task DeletePlan() {
        // Arrange
        var mock = new Mock<IPackagePlanService>();
        mock.Setup(s => s.DeletePlan(1)).ReturnsAsync(true);

        // Act
        var result = await mock.Object.DeletePlan(1);

        // Assert
        Assert.True(result);
    }
}
