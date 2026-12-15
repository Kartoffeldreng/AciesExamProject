using System.Globalization;
using System.Text;
using AciesExamProject.DTOs;
using AciesExamProject.Models;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Services;

public class ImportService : IImportService
{
    private readonly IOrderService _orderService;
    private readonly IElementService _elementService;
    
    public ImportService(IOrderService orderService, IElementService elementService) {
        _orderService = orderService;
        _elementService = elementService;
    }
    
    public async Task<Order> ImportFromCsv(Stream csvStream, string userId)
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

        var headerLine = await reader.ReadLineAsync();
        if (string.IsNullOrWhiteSpace(headerLine))
        {
            throw new InvalidDataException("CSV-filen mangler indhold eller en gyldig header-linje");
        }

        var lineNumber = 1;
        string? line;

        while ((line = await reader.ReadLineAsync()) is not null)
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var cols = line.Split(';');
            if (cols.Length < 11)
            {
                throw new FormatException($"Linje {lineNumber}: Forventede 11 kolonner adskilt af ';'");
            }

            var deliveryAddress = cols[0].Trim();
            if (string.IsNullOrWhiteSpace(deliveryAddress))
            {
                throw new ArgumentException($"Linje {lineNumber}: DeliveryAddress skal udfyldes.", nameof(csvStream));
            }

            if (!double.TryParse(cols[1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var height) || height <= 0)
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Height '{cols[1]}'.");
            }

            if (!double.TryParse(cols[2].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var width) || width <= 0)
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Width '{cols[2]}'.");
            }

            if (!double.TryParse(cols[3].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var length) || length <= 0)
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Length '{cols[3]}'.");
            }

            if (!double.TryParse(cols[4].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var weight) || weight <= 0)
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Weight '{cols[4]}'.");
            }

            if (!bool.TryParse(cols[5].Trim(), out var rotatable))
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Rotatable '{cols[5]}'.");
            }

            if (!bool.TryParse(cols[6].Trim(), out var specialElement))
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig SpecialElement '{cols[6]}'.");
            }

            var palletType = cols[7].Trim();

            if (!int.TryParse(cols[8].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var batchNumber))
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig BatchNumber '{cols[8]}'.");
            }

            if (!bool.TryParse(cols[9].Trim(), out var isGeometry))
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig IsGeometry '{cols[9]}'.");
            }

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

        if (rows.Count == 0)
        {
            throw new InvalidDataException("CSV-filen indeholder ingen elementer at importere.");
        }

        var order = new Order
        {
            UserId = userId,
            CreatedDate = DateTime.UtcNow
        };

        var createdOrder = await _orderService.Create(order);
        int orderId = createdOrder.Id;

        var createdElements = new List<Element>();

        foreach (var row in rows)
        {
            var element = new Element
            {
                OrderId = orderId,
                Height = row.Height,
                Width = row.Width,
                Length = row.Length,
                Weight = row.Weight,
                BatchNumber = row.BatchNumber,
                Rotatable = row.Rotatable,
                SpecialElement = row.SpecialElement,
                PalletType = row.PalletType,
                IsGeometry = row.IsGeometry,
                Brand = row.Brand
            };

            var savedElement = await _elementService.Create(element);
            createdElements.Add(savedElement);
        }

        createdOrder.Elements = createdElements;
        return createdOrder;
    }
}