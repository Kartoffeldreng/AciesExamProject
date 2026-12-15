
using AciesExamProject.Models;
using AciesExamProject.Services;
using Moq;
using Xunit;

namespace AciesExamProject.Tests.ServicesTest;

public class OrderServiceMockTest {
    [Fact]
    public async Task GetAll() {
        var orders = new List<Order>
        {
            new Order { Id = 1, UserId = "user1" },
            new Order { Id = 2, UserId = "user2" }
        };

        var mock = new Mock<IOrderService>();
        mock.Setup(s => s.GetAll()).ReturnsAsync(orders);

        var result = await mock.Object.GetAll();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetById() {
        var order = new Order { Id = 1, UserId = "user1" };

        var mock = new Mock<IOrderService>();
        mock.Setup(s => s.GetById(1)).ReturnsAsync(order);

        var result = await mock.Object.GetById(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task GetByIdNotFound() {
        var mock = new Mock<IOrderService>();
        mock.Setup(s => s.GetById(99)).ReturnsAsync((Order?)null);

        var result = await mock.Object.GetById(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task Create() {
        var order = new Order { Id = 1, UserId = "user1" };

        var mock = new Mock<IOrderService>();
        mock.Setup(s => s.Create(order)).ReturnsAsync(order);

        var result = await mock.Object.Create(order);

        Assert.Equal(order, result);
    }

    [Fact]
    public async Task Update() {
        var order = new Order { Id = 1, UserId = "user1" };

        var mock = new Mock<IOrderService>();
        mock.Setup(s => s.Update(order)).ReturnsAsync(true);

        var result = await mock.Object.Update(order);

        Assert.True(result);
    }

    [Fact]
    public async Task Delete() {
        var mock = new Mock<IOrderService>();
        mock.Setup(s => s.Delete(1)).ReturnsAsync(true);

        var result = await mock.Object.Delete(1);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteNotFound() {
        var mock = new Mock<IOrderService>();
        mock.Setup(s => s.Delete(99)).ReturnsAsync(false);

        var result = await mock.Object.Delete(99);

        Assert.False(result);
    }
}
