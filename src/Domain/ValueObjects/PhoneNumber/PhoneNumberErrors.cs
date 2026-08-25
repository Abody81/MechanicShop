
using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.ValueObjects.PhoneNumber;

public static class PhoneNumberErrors
{
    public const string className = "PhoneNumber";

    public static Error EmptyPhoneNumber = Error.Empty(className, "PhoneNumber", "Phone number");

    public static Error MinLengthExceeded = Error.TooShort(className, "PhoneNumber", PhoneNumber.MinPhoneNumberLength, "Phone number");
    public static Error MaxLengthExceeded = Error.TooLong(className, "PhoneNumber", PhoneNumber.MaxPhoneNumberLength, "Phone number");

    public static Error InvalidPhoneNumber = Error.Invalid(className, "PhoneNumber", "Phone number");

}




