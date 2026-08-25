using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using MechanicShop.Domain.Results;

[assembly: InternalsVisibleTo("Infrastructure")]

namespace MechanicShop.Domain.ValueObjects.PhoneNumber;

public record class PhoneNumber
{
    public const short MinPhoneNumberLength = 8;
    public const short MaxPhoneNumberLength = 15;

    public static readonly Regex PhoneRegex = new(@"^\+?\d[\d\s\(\)-]*$", RegexOptions.Compiled);

    public string Value { get; } = null!;

    private PhoneNumber() { }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    public static Result<PhoneNumber> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return PhoneNumberErrors.EmptyPhoneNumber;

        value = value.Trim();

        if (value.Length < MinPhoneNumberLength)
            return PhoneNumberErrors.MinLengthExceeded;

        if (value.Length > MaxPhoneNumberLength)
            return PhoneNumberErrors.MaxLengthExceeded;

        if (!PhoneRegex.IsMatch(value))
            return PhoneNumberErrors.InvalidPhoneNumber;

        return new PhoneNumber(value);
    }

     internal static PhoneNumber FromPersistence(string value)
        => new(value);
}
