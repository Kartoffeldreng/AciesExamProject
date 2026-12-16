    using AciesExamProject.Data;
    using AciesExamProject.Models;
    using Microsoft.EntityFrameworkCore;

    namespace AciesExamProject.Services;

    public class OrderService : IOrderService {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context) {
            _context = context;
        }

        public async Task<List<Order>> GetAll() {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.PostalCode)
                .Include(o => o.Elements)
                .OrderByDescending(o => o.CreatedDate)
                .ThenBy(o => o.Id)
                .ToListAsync();
        }
        
        public async Task<Order?> GetById(int id) {
            return await _context.Orders
                .Include(o => o.Elements)
                .Include(o => o.PostalCode)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
        
        public async Task<Order> Create(Order order) {
            ValidateOrder(order);
            order.PostalCode = await ResolvePostalCode(order.PostalCode!);
            
            _context.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<bool> Update(Order order) {
            ValidateOrder(order);

            var existing = await _context.Orders
                .Include(o => o.Elements)
                .Include(o => o.PostalCode)
                .FirstOrDefaultAsync(o => o.Id == order.Id);

            if (existing is null) {
                return false;
            }

            if (existing.Completed) {
                return false;
            }

            existing.Completed = order.Completed;
            existing.PackagePlanId = order.PackagePlanId;
            existing.StreetAddress = order.StreetAddress;
            existing.PostalCode = await ResolvePostalCode(order.PostalCode!);
            
            // Fjerner elementer som ikke findes i den opdaterede ordre
            var elementsToRemove = existing.Elements
                .Where(ex => ex.Id != 0 && order.Elements.All(inc => inc.Id != ex.Id))
                .ToList();

            foreach (var element in elementsToRemove) {
                if (element.PalletId.HasValue) {
                    throw new InvalidOperationException(
                        $"Elementet med Id {element.Id} kan ikke fjernes, fordi den er tildelt en palle");
                }

                existing.Elements.Remove(element);
                _context.Elements.Remove(element);
            }

            // Tilføj nye elementer
            foreach (var incoming in order.Elements) {
                var alreadyExists = incoming.Id != 0 &&
                                    existing.Elements.Any(ex => ex.Id == incoming.Id);

                if (!alreadyExists) {
                    existing.Elements.Add(incoming);
                }
            }
            
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<bool> Delete(int id) {
            var existingOrder = await _context.Orders
                .Include(o => o.Elements)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (existingOrder is null) {
                return false;
            }
            
            if (existingOrder.Completed) {
                return false;
            }
            
            var isAssignedToPackagePlan = existingOrder.PackagePlanId.HasValue;
            
            if (isAssignedToPackagePlan) {
                return false;
            }

            var hasAssignedElements = existingOrder.Elements.Any(e => e.PalletId.HasValue);
            if (hasAssignedElements) {
                throw new InvalidOperationException(
                    $"Ordren med Id {id} kan ikke slettes, fordi den indeholder elementer, der er tildelt en palle");
            }
            
            _context.Orders.Remove(existingOrder);
            await _context.SaveChangesAsync();
            return true;
        }
        
        private static void ValidateOrder(Order order) {
            // Håndterer om en ordre eksisterer
            ArgumentNullException.ThrowIfNull(order);
            
            // Tjek at UserId er der
            if (string.IsNullOrWhiteSpace(order.UserId)) {
                throw new ArgumentException("UserId skal udfyldes", nameof(order));
            }

            if (string.IsNullOrWhiteSpace(order.StreetAddress) ||
                order.StreetAddress.Length > 200 ||
                order.PostalCode is null ||
                string.IsNullOrWhiteSpace(order.PostalCode.ZipCode) ||
                order.PostalCode.ZipCode.Length > 20 ||
                string.IsNullOrWhiteSpace(order.PostalCode.CityName) ||
                order.PostalCode.CityName.Length > 100) {
                throw new ArgumentException("Leveringsadresse, postnummer og by skal udfyldes korrekt", nameof(order));
            }
            
            // Tjek at målene ikke er negative
            foreach (var element in order.Elements) {
                ArgumentNullException.ThrowIfNull(element);

                if (element.Height <= 0 || element.Weight <= 0 || element.Length <= 0 || element.Width <= 0) {
                    throw new ArgumentException("Længde, bredde, højde og vægt skal være større end 0", nameof(element));
                }

                if (element.BatchNumber < 0) {
                    throw new ArgumentException("BatchNumber må ikke være negativt", nameof(order));
                }
            }
        }

        private async Task<PostalCode> ResolvePostalCode(PostalCode postalCode) {
            var existing = await _context.PostalCodes
                .SingleOrDefaultAsync(candidate => candidate.ZipCode == postalCode.ZipCode);

            if (existing is not null) {
                if (!string.Equals(existing.CityName, postalCode.CityName, StringComparison.OrdinalIgnoreCase)) {
                    throw new ArgumentException(
                        $"Postnummeret '{postalCode.ZipCode}' er allerede knyttet til byen '{existing.CityName}'.",
                        nameof(postalCode));
                }

                return existing;
            }

            return postalCode;
        }
    }