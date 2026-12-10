using System.Globalization;
using System.Text;
using AciesExamProject.DTOs;
using AciesExamProject.Models;

namespace AciesExamProject.Services;

public class ImportService
{
    private readonly OrderService _orderService;
    public ImportService(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<List<Order>> ImportFromCsv(Stream csvStream, string userId)
    {
        if (csvStream is null || !csvStream.CanRead)
        {
            throw new ArgumentException("Streamen er ugyldig eller kan ikke læses", nameof(csvStream));
        }

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("UserId skal udfyldes", nameof(userId));
        }

        var rows = new List<OrderImportRowDto>();

        using var reader = new StreamReader(
            csvStream,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);

        // Spring header-linje over
        var headerLine = await reader.ReadLineAsync();
        if (string.IsNullOrWhiteSpace(headerLine))
            throw new InvalidDataException("CSV-filen mangler indhold eller en gyldig header-linje");

        var lineNumber = 1;
        string? line;

        while ((line = await reader.ReadLineAsync()) is not null)
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            var cols = line.Split(';');
            if (cols.Length < 11)
                throw new FormatException($"Linje {lineNumber}: Forventede 11 kolonner adskilt af ';'");

            var deliveryAddress = cols[0].Trim();
            if (string.IsNullOrWhiteSpace(deliveryAddress))
                throw new ArgumentException($"Linje {lineNumber}: DeliveryAddress skal udfyldes.", nameof(csvStream));
            
            if (!double.TryParse(cols[1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var height))
                throw new FormatException($"Linje {lineNumber}: Ugyldig Height '{cols[1]}'.");

            if (!double.TryParse(cols[2].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var width))
                throw new FormatException($"Linje {lineNumber}: Ugyldig Width '{cols[2]}'.");

            if (!double.TryParse(cols[3].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var length))
                throw new FormatException($"Linje {lineNumber}: Ugyldig Length '{cols[3]}'.");

            if (!double.TryParse(cols[4].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var weight))
                throw new FormatException($"Linje {lineNumber}: Ugyldig Weight '{cols[4]}'.");

            if (!bool.TryParse(cols[5].Trim(), out var rotatable))
                throw new FormatException($"Linje {lineNumber}: Ugyldig Rotatable '{cols[5]}'.");

            if (!bool.TryParse(cols[6].Trim(), out var specialElement))
                throw new FormatException($"Linje {lineNumber}: Ugyldig SpecialElement '{cols[6]}'.");

            var palletType = cols[7].Trim();
            
            if (!int.TryParse(cols[8].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var batchNumber))
                throw new FormatException($"Linje {lineNumber}: Ugyldig BatchNumber '{cols[8]}'.");

            if (!bool.TryParse(cols[9].Trim(), out var isGeometry))
                throw new FormatException($"Linje {lineNumber}: Ugyldig IsGeometry '{cols[9]}'.");

            var brand = cols[10].Trim();
            
            rows.Add(new OrderImportRowDto(
                deliveryAddress,
                height,
                width,
                length,
                weight,
                rotatable,
                specialElement,
                palletType,
                batchNumber,
                isGeometry,
                brand
            ));
        }
        
        // Konverter DTO til Order og Element entiteter
        var createdOrders = new List<Order>();

        foreach (var group in rows.GroupBy(r => r.DeliveryAddress))
        {
            var order = new Order
            {
                UserId = userId,
                CreatedDate = DateTime.UtcNow,
                Elements = group.Select(r => new Element
                {
                    Height = r.Height,
                    Width = r.Width,
                    Length = r.Length,
                    Weight = r.Weight,
                    BatchNumber = r.BatchNumber,
                    Rotatable = r.Rotatable,
                    SpecialElement = r.SpecialElement,
                    PalletType = r.PalletType,
                    IsGeometry = r.IsGeometry,
                    Brand = r.Brand
                }).ToList()
            };

            var saved = await _orderService.Create(order);
            createdOrders.Add(saved);
        }

        return createdOrders;
    }
}