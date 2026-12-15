using AciesExamProject.Data;
using AciesExamProject.DTOs;
using AciesExamProject.Models;
using AciesExamProject.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AciesExamProjects.Tests.ServicesTest {
    public class ElementServiceTest {

        private AppDbContext CreateContext() {
            // Guid.NewGuid.ToString genererer et unikt id som tekst
            var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            return new AppDbContext(options);
                
            }

        [Fact]
        public async Task GetAll_ReturnsAllElements() {
            // Arrange
            using var context = CreateContext();

            var order = new Order() {
                UserId = "test-user",
                
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();

            context.Elements.AddRange(new Element {
                OrderId = order.Id,
                Length = 100,
                Width = 50,
                Height = 30,
                Weight = 25,
                BatchNumber = 1,
                Brand = "TestBrand",
                PalletType = "TestPalle"
            },
            new Element {
                OrderId = order.Id,
                Length = 200,
                Width = 60,
                Height = 40,
                Weight = 30,
                BatchNumber = 2,
                Brand = "TestBrand",
                PalletType = "TestPalle"
            }
          );

        await context.SaveChangesAsync();

        var service = new ElementService(context);

            // Act

            var result = await service.GetAll();

            // Assert
            Assert.Equal(2, result.Count);
        }
      }
    }

