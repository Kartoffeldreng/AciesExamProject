using System.Data;
using System.Globalization;
using System.Text;
using AciesExamProject.Data;
using AciesExamProject.DTOs;
using AciesExamProject.Models;
using AciesExamProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AciesExamProject.Services;

public class ImportService : IImportService
{
    private static readonly string[] ExpectedHeaders =
    [
        "StreetAddress",
        "PostalCode",
        "CityName",
        "Height",
        "Width",
        "Length",
        "Weight",
        "Rotatable",
        "SpecialElement",
        "PalletType",
        "BatchNumber",
        "IsGeometry",
        "Brand"
    ];

    private readonly AppDbContext _context;

    public ImportService(AppDbContext context)
    {
        _context = context;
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

        var headers = headerLine.Split(';').Select(header => header.Trim()).ToArray();
        if (!headers.SequenceEqual(ExpectedHeaders, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidDataException(
                $"CSV-headeren skal være: {string.Join(';', ExpectedHeaders)}");
        }

        string? streetAddress = null;
        string? postalCode = null;
        string? cityName = null;
        var rows = new List<OrderImportRowDto>();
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
            if (cols.Length != ExpectedHeaders.Length)
            {
                throw new FormatException(
                    $"Linje {lineNumber}: Forventede {ExpectedHeaders.Length} kolonner adskilt af ';'.");
            }

            var rowStreetAddress = cols[0].Trim();
            var rowPostalCode = cols[1].Trim();
            var rowCityName = cols[2].Trim();

            if (string.IsNullOrWhiteSpace(rowStreetAddress) || rowStreetAddress.Length > 200)
            {
                throw new FormatException(
                    $"Linje {lineNumber}: StreetAddress skal udfyldes og må højst være 200 tegn.");
            }

            if (string.IsNullOrWhiteSpace(rowPostalCode) || rowPostalCode.Length > 20)
            {
                throw new FormatException(
                    $"Linje {lineNumber}: PostalCode skal udfyldes og må højst være 20 tegn.");
            }

            if (string.IsNullOrWhiteSpace(rowCityName) || rowCityName.Length > 100)
            {
                throw new FormatException(
                    $"Linje {lineNumber}: CityName skal udfyldes og må højst være 100 tegn.");
            }

            if (streetAddress is null)
            {
                streetAddress = rowStreetAddress;
                postalCode = rowPostalCode;
                cityName = rowCityName;
            }
            else if (!string.Equals(streetAddress, rowStreetAddress, StringComparison.OrdinalIgnoreCase) ||
                     !string.Equals(postalCode, rowPostalCode, StringComparison.OrdinalIgnoreCase) ||
                     !string.Equals(cityName, rowCityName, StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatException(
                    $"Linje {lineNumber}: Alle rækker i samme CSV-import skal have samme leveringsadresse.");
            }

            if (!double.TryParse(cols[3].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var height) || height <= 0)
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Height '{cols[3]}'.");
            }

            if (!double.TryParse(cols[4].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var width) || width <= 0)
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Width '{cols[4]}'.");
            }

            if (!double.TryParse(cols[5].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var length) || length <= 0)
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Length '{cols[5]}'.");
            }

            if (!double.TryParse(cols[6].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var weight) || weight <= 0)
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Weight '{cols[6]}'.");
            }

            if (!bool.TryParse(cols[7].Trim(), out var rotatable))
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig Rotatable '{cols[7]}'.");
            }

            if (!bool.TryParse(cols[8].Trim(), out var specialElement))
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig SpecialElement '{cols[8]}'.");
            }

            var palletType = cols[9].Trim();
            if (string.IsNullOrWhiteSpace(palletType))
            {
                throw new FormatException($"Linje {lineNumber}: PalletType skal udfyldes.");
            }

            if (!int.TryParse(cols[10].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var batchNumber) ||
                batchNumber < 0)
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig BatchNumber '{cols[10]}'.");
            }

            if (!bool.TryParse(cols[11].Trim(), out var isGeometry))
            {
                throw new FormatException($"Linje {lineNumber}: Ugyldig IsGeometry '{cols[11]}'.");
            }

            var brand = cols[12].Trim();
            if (string.IsNullOrWhiteSpace(brand))
            {
                throw new FormatException($"Linje {lineNumber}: Brand skal udfyldes.");
            }

            rows.Add(new OrderImportRowDto(
                height,
                width,
                length,
                weight,
                rotatable,
                specialElement,
                palletType,
                batchNumber,
                isGeometry,
                brand));
        }

        if (rows.Count == 0 || streetAddress is null || postalCode is null || cityName is null)
        {
            throw new InvalidDataException("CSV-filen indeholder ingen elementer at importere.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var postalCodeEntity = await _context.PostalCodes
            .SingleOrDefaultAsync(postal => postal.ZipCode == postalCode);

        if (postalCodeEntity is not null &&
            !string.Equals(postalCodeEntity.CityName, cityName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException(
                $"Postnummeret '{postalCode}' er allerede knyttet til byen '{postalCodeEntity.CityName}'.");
        }

        postalCodeEntity ??= new PostalCode
        {
            ZipCode = postalCode,
            CityName = cityName
        };

        var order = new Order
        {
            UserId = userId,
            CreatedDate = DateTime.UtcNow,
            StreetAddress = streetAddress,
            PostalCode = postalCodeEntity,
            Elements = rows.Select(row => new Element
            {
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
            }).ToList()
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return order;
    }
}
