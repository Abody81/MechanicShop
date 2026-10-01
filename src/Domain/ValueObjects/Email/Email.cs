using System.Runtime.CompilerServices;
using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.ValueObjects.Email;

public record class Email
{
    public const short MaxLength = 100;
    public const short MinLength = 6;

    public string Value { get; init; } = null!;

    private Email() { }

    private Email(string value)
    {
        Value = value;
    }

    private static bool IsValidEmail(string email)
    {
        if (email.Length < MinLength)
            return false;

        if (!char.IsLetterOrDigit(email[0]))
            return false;

        if (!email.Contains('@'))
            return false;

        return true;
    }

    public static Result<Email> Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return EmailErrors.EmailEmpty;

        email = email.Trim();

        var errors = new List<Error>();

        if (email.Length > MaxLength)
            errors.Add(EmailErrors.EmailExceedsMaxLength);

        if (!IsValidEmail(email))
            errors.Add(EmailErrors.EmailInvalid);

        // return
        if (errors.Any()) return errors;

        return new Email(email);
    }
}
