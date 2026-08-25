using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.ValueObjects.Email;

public static class EmailErrors
{
    public const string ClassName = "Email";

    public static Error EmailEmpty = Error.Empty(ClassName, "Email", "Email");

    public static Error EmailExceedsMaxLength =  Error.TooLong(ClassName, "Email", Email.MaxLength , "Email");

    public static Error EmailInvalid = Error.Invalid(ClassName, "Email", "Email");


}
