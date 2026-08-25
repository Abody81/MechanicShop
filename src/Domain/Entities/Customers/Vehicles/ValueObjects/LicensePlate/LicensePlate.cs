using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using MechanicShop.Domain.Results;

[assembly: InternalsVisibleTo("Infrastructure")]

namespace MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

public sealed record class LicensePlate
{
    public const short MinLicensePlateLength = 2;
    public const short MaxLicensePlateLength = 8;

    public static readonly Regex PlateRegex = new(@"^[A-Z0-9\s\-]+$", RegexOptions.Compiled);

    public string Value { get; } = null!;

    private LicensePlate() { }

    private LicensePlate(string value) => Value = value;

    public static Result<LicensePlate> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return LicensePlateErrors.EmptyLicensePlate;

        value = value.Trim().ToUpperInvariant();

        if (value.Length < MinLicensePlateLength)
            return LicensePlateErrors.MinLengthExceeded;

        if (value.Length > MaxLicensePlateLength)
            return LicensePlateErrors.MaxLengthExceeded;

        // Invalid
        if (!char.IsLetterOrDigit(value[0]))
            return LicensePlateErrors.InvalidLicensePlate;

        if (!PlateRegex.IsMatch(value))
            return LicensePlateErrors.InvalidLicensePlate;

        return new LicensePlate(value);
    }

    internal static LicensePlate FromPersistence(string value)
        => new(value);
}
