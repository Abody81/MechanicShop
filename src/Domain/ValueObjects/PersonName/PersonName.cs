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
        if (string.IsNullOrWhiteSpace(firstName))
            return PersonNameErrors.EmptyFirstName;

        if (string.IsNullOrWhiteSpace(lastName))
            return PersonNameErrors.EmptyLastName;

        firstName = firstName.Trim();
        lastName = lastName.Trim();

        if (firstName.Length > MaxFirstNameLength)
            return PersonNameErrors.ExceededMaxLengthFirstName;

        if (lastName.Length > MaxLastNameLength)
            return PersonNameErrors.ExceededMaxLengthLastName;

        // Invlid 
        if (!firstName.Any(char.IsLetter))
            return PersonNameErrors.InvalidFirstName;

        if (!lastName.Any(char.IsLetter))
            return PersonNameErrors.InvalidLastName;

        if (!NameRegex.IsMatch(firstName))
            return PersonNameErrors.InvalidFirstName;

        if (!NameRegex.IsMatch(lastName))
            return PersonNameErrors.InvalidLastName;

        return new PersonName(firstName, lastName);
    }

}
