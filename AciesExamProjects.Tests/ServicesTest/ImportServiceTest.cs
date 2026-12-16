
using AciesExamProject.Models;
using AciesExamProject.Services.Interfaces;
using Moq;
using Xunit;

namespace AciesExamProjects.Tests.ServicesTest;

public class ImportServiceMockTest {
    [Fact]
    public async Task ImportFromCsv_ReturnsOrder() {
        // Arrange
        var mockService = new Mock<IImportService>();

        var userId = "test-user";

        var expectedOrder = new Order {
            Id = 1,
            UserId = userId
        };

        var csvStream = new MemoryStream();

        mockService
            .Setup(s => s.ImportFromCsv (
                It.IsAny<Stream>(),
                userId))
            .ReturnsAsync(expectedOrder);

        // Act
        var result = await mockService.Object.ImportFromCsv (
            csvStream,
            userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(userId, result.UserId);

        mockService.Verify (
            s => s.ImportFromCsv (
                It.IsAny<Stream>(),
                userId),
            Times.Once);

        csvStream.Dispose();
    }
}
