
using AciesExamProject.Models;
using AciesExamProject.Services.Interfaces;
using Moq;
using System.Timers;
using Xunit;

namespace AciesExamProjects.Tests.ServicesTest;

public class ImportServiceMockTest {
    [Fact]
    public async Task ImportFromCsv_ReturnsOrders() {
        // Arrange
        var mockService = new Mock<IImportService>();

        var userId = "test-user";

        var orders = new List<Order>
        {
            new Order
            {
                Id = 1,
                UserId = userId
            },
            new Order
            {
                Id = 2,
                UserId = userId
            }
        };

        using var csvStream = new MemoryStream();

        mockService
            .Setup(s => s.ImportFromCsv(
                It.IsAny<Stream>(),
                userId))
            .ReturnsAsync(orders);

        // Act
        var result = await mockService.Object.ImportFromCsv(
            csvStream,
            userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, order => Assert.Equal(userId, order.UserId));

        mockService.Verify(
            s => s.ImportFromCsv(
                It.IsAny<Stream>(),
                userId),
            Times.Once);
    }
}
