using System.Runtime.CompilerServices;
using MechanicShop.Domain.Results;

[assembly: InternalsVisibleTo("Infrastructure")]

namespace MechanicShop.Domain.ValueObjects.Email;

public record class Email
{
    public const short MaxLength = 50;
    public const short MinmumLength = 6;

    public string Value { get; init; } = null!;

    private Email() { }

    private Email(string value)
    {
        Value = value;
    }

    private static bool IsValidEmail(string email)
    {
        if (email.Length < MinmumLength)
            return false;

        if (!char.IsLetterOrDigit(email[0]))
            return false;

        if (!email.Contains('@') || !email.Contains('.'))
            return false;

        return true;
    }

    public static Result<Email> Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return EmailErrors.EmailEmpty;

        email = email.Trim();

        if (email.Length > MaxLength)
            return EmailErrors.EmailExceedsMaxLength;

        if (!IsValidEmail(email))
            return EmailErrors.EmailInvalid;

        return new Email(email);
    }

    internal static Email FromPersistence(string value)
       => new(value);
}
