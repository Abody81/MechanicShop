using MechanicShop.Domain.Results;

namespace Domain.ValueObjects.Name;

public static class PersonNameErrors
{
    public const string className = "PersonName";

    public static Error EmptyFirstName = Errors.Empty(className, "FirstName", "First name");
    public static Error EmptyLastName = Errors.Empty(className, "LastName", "Last name");

    public static Error ExceededMaxLengthFirstName = Errors.TooLong(className, "FirstName", PersonName.MaxFirstNameLength, "First name");
    public static Error ExceededMaxLengthLastName = Errors.TooLong(className, "LastName", PersonName.MaxLastNameLength, "Last name");

    public static Error InvalidFirstName = Errors.Invalid(className, "FirstName", "First name");
    public static Error InvalidLastName = Errors.Invalid(className, "LastName", "Last name");


}
