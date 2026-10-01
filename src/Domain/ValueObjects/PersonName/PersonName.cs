using System.Text.RegularExpressions;
using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.ValueObjects.PersonName;

public record class PersonName
{
    public const short MaxFirstNameLength = 30;
    public const short MaxLastNameLength = 30;

    public static readonly Regex NameRegex = new Regex(@"^[a-zA-Z\-']+$", RegexOptions.Compiled);

    public string FirstName { get; } = null!;
    public string LastName { get; } = null!;

    private PersonName() { }

    private PersonName(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public static Result<PersonName> Create(string firstName, string lastName)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(firstName))
            errors.Add(PersonNameErrors.EmptyFirstName);

        if (string.IsNullOrWhiteSpace(lastName))
            errors.Add(PersonNameErrors.EmptyLastName);

        // return
        if (errors.Any()) return errors;

        firstName = firstName.Trim();
        lastName = lastName.Trim();

        if (firstName.Length > MaxFirstNameLength)
            errors.Add(PersonNameErrors.ExceededMaxLengthFirstName);

        if (lastName.Length > MaxLastNameLength)
            errors.Add(PersonNameErrors.ExceededMaxLengthLastName);

        // return
        if (errors.Any()) return errors;

        if (!firstName.Any(char.IsLetter))
            errors.Add(PersonNameErrors.InvalidFirstName);

        if (!lastName.Any(char.IsLetter))
            errors.Add(PersonNameErrors.InvalidLastName);

        if (!NameRegex.IsMatch(firstName))
            errors.Add(PersonNameErrors.InvalidFirstName);

        if (!NameRegex.IsMatch(lastName))
            errors.Add(PersonNameErrors.InvalidLastName);

        // return
        if (errors.Any()) return errors;

        return new PersonName(firstName, lastName);
    }

}
