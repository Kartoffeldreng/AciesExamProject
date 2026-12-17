using AciesExamProject.Models;
using AciesExamProject.Services;
using Xunit;

namespace AciesExamProjects.Tests.ServicesTest {
    public class OptimizationAlgorithmServiceTests {
        private static Settings CreateDefaultSettings() {
            return new Settings {
                MaxLayers = 1,
                MaxSpaces = 5,
                MaxRotatableWeight = 100.0,
                MaxStackingHeight = 150.0,
                EndPlateAddition = 10.0,
                MaxElementStackingWeight = 40.0
            };
        }

        private static Pallet CreatePallet() {
            return new Pallet {
                Id = 1,
                Type = "EU",
                Length = 120.0,
                Width = 80.0,
                Height = 15,
                Weight = 25.0,
                MaxHeight = 130.0,
                MaxWeight = 500.0,
                ExcessLength = 20.0,
                SpaceBuffer = 5.0,
                SpecialPallet = false,
                Active = true
            };
        }

        [Fact]
        public void CalculatePackagePlan_PlacesSpecialElementAloneOnPallet() {
            // Arrange
            IOptimizationAlgorithmService service = new OptimizationAlgorithmService();
            Settings settings = CreateDefaultSettings();
            List<Pallet> pallets = new List<Pallet> { CreatePallet() };

            Order order = new Order {
                Id = 1,
                UserId = "user1",
                Elements = new List<Element> {
                    new Element {
                        Id = 1,
                        Length = 100.0,
                        Width = 50.0,
                        Height = 20.0,
                        Weight = 30.0,
                        Rotatable = false,
                        SpecialElement = true
                    },
                    new Element {
                        Id = 2,
                        Length = 80.0,
                        Width = 40.0,
                        Height = 10.0,
                        Weight = 20.0,
                        Rotatable = true,
                        SpecialElement = false
                    },
                    new Element {
                        Id = 3,
                        Length = 70.0,
                        Width = 30.0,
                        Height = 15.0,
                        Weight = 25.0,
                        Rotatable = true,
                        SpecialElement = false
                    }
                }
            };

            // Act
            PackagePlan plan = service.CalculatePackagePlan(new List<Order> { order }, pallets, settings);

            // Assert
            Assert.Equal(2, plan.Pallets.Count);
            Assert.Contains(plan.Pallets, p => p.Elements.Count == 1 && p.Elements.First().Id == 1);
        }

        [Theory]
        [InlineData(39.9, 1)] // Lige under grænsen -> 1 palle
        [InlineData(40.0, 1)] // Præcis på grænsen -> 1 palle
        [InlineData(40.1, 2)] // Lige over grænsen -> ny palle åbnes
        public void CalculatePackagePlan_RespectsPalletMaxWeightBoundary(double secondElementWeight, int expectedPallets) {
            // Arrange: Palle med maks. vægt på 100 kg og første element på 60 kg
            IOptimizationAlgorithmService service = new OptimizationAlgorithmService();
            Settings settings = CreateDefaultSettings();
            Pallet pallet = CreatePallet();
            pallet.MaxWeight = 100.0;

            Order order = new Order {
                Id = 1,
                UserId = "user-1",
                Elements = new List<Element>
                {
                new Element { Id = 1, Length = 100, Width = 20, Height = 50, Weight = 60.0 },
                new Element { Id = 2, Length = 90, Width = 20, Height = 50, Weight = secondElementWeight }
            }
            };

            // Act
            PackagePlan plan = service.CalculatePackagePlan(
                new List<Order> { order },
                new List<Pallet> { pallet },
                settings);

            // Assert
            Assert.Equal(expectedPallets, plan.Pallets.Count);
        }

        [Theory]
        [InlineData(37.5, 1)] // 37.5 + 37.5 + 5 (SpaceBuffer) = 80.0 cm -> passer på 1 palle
        [InlineData(37.6, 2)] // 37.6 + 37.6 + 5 (SpaceBuffer) = 80.2 cm -> kræver 2 paller
        public void CalculatePackagePlan_RespectsPalletWidthAndSpaceBufferBoundary(double elementWidth, int expectedPallets) {
            // Arrange: Pallebredde = 80 cm, SpaceBuffer = 5 cm
            IOptimizationAlgorithmService service = new OptimizationAlgorithmService();
            Settings settings = CreateDefaultSettings();
            List<Pallet> pallets = new List<Pallet> { CreatePallet() };

            Order order = new Order {
                Id = 1,
                UserId = "user-1",
                Elements = new List<Element>
                {
                new Element { Id = 1, Length = 100, Width = elementWidth, Height = 50, Weight = 10 },
                new Element { Id = 2, Length = 90, Width = elementWidth, Height = 50, Weight = 10 }
            }
            };

            // Act
            PackagePlan plan = service.CalculatePackagePlan(new List<Order> { order }, pallets, settings);

            // Assert
            Assert.Equal(expectedPallets, plan.Pallets.Count);
        }

        [Theory]
        [InlineData(99.9, true)]   // Lige under MaxRotatableWeight -> må roteres og passer
        [InlineData(100.0, true)]  // Præcis på MaxRotatableWeight -> må roteres og passer
        [InlineData(100.1, false)] // Lige over MaxRotatableWeight -> må ikke roteres og fejler
        public void CalculatePackagePlan_RespectsMaxRotatableWeightBoundary(double weight, bool shouldFit) {
            // Arrange: Element er 140 cm højt (over MaxHeight = 130), men 100 cm langt (passer hvis roteret)
            IOptimizationAlgorithmService service = new OptimizationAlgorithmService();
            Settings settings = CreateDefaultSettings();
            settings.MaxRotatableWeight = 100.0;
            List<Pallet> pallets = new List<Pallet> { CreatePallet() };

            Order order = new Order {
                Id = 1,
                UserId = "user-1",
                Elements = new List<Element>
                {
                new Element { Id = 1, Length = 100, Width = 20, Height = 140, Weight = weight, Rotatable = true }
            }
            };

            // Act & Assert
            if (shouldFit) {
                PackagePlan plan = service.CalculatePackagePlan(new List<Order> { order }, pallets, settings);
                Assert.Single(plan.Pallets);
            } else {
                Assert.Throws<InvalidOperationException>(() =>
                    service.CalculatePackagePlan(new List<Order> { order }, pallets, settings));
            }
        }

        [Fact]
        public void CalculatePackagePlan_ThrowsInvalidOperationExceptionWhenElementExceedsAllPallets() {
            // Arrange: Element er 300 cm langt og kan ikke roteres
            IOptimizationAlgorithmService service = new OptimizationAlgorithmService();
            Settings settings = CreateDefaultSettings();
            List<Pallet> pallets = new List<Pallet> { CreatePallet() };

            Order order = new Order {
                Id = 1,
                UserId = "user-1",
                Elements = new List<Element>
                {
                new Element { Id = 1, Length = 300, Width = 20, Height = 50, Weight = 20, Rotatable = false }
            }
            };

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                service.CalculatePackagePlan(new List<Order> { order }, pallets, settings));
        }

        [Fact]
        public void CalculatePackagePlan_ThrowsArgumentExceptionWhenNoOrdersProvided() {
            // Arrange
            IOptimizationAlgorithmService service = new OptimizationAlgorithmService();
            Settings settings = CreateDefaultSettings();
            List<Pallet> pallets = new List<Pallet> { CreatePallet() };

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                service.CalculatePackagePlan(new List<Order>(), pallets, settings));
        }
    }
}
