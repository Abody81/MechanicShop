using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.ValueObjects.PersonName;

public static class PersonNameErrors
{
    public const string className = "PersonName";

    public static Error EmptyFirstName = Error.Empty(className, "FirstName", "First name");
    public static Error EmptyLastName = Error.Empty(className, "LastName", "Last name");

    public static Error ExceededMaxLengthFirstName = Error.TooLong(className, "FirstName", PersonName.MaxFirstNameLength, "First name");
    public static Error ExceededMaxLengthLastName = Error.TooLong(className, "LastName", PersonName.MaxLastNameLength, "Last name");

    public static Error InvalidFirstName = Error.Invalid(className, "FirstName", "First name");
    public static Error InvalidLastName = Error.Invalid(className, "LastName", "Last name");
    
}
