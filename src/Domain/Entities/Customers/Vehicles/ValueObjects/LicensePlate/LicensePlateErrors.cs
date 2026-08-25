using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

public static class LicensePlateErrors
{
    public const string className = "LicensePlate";

    public static Error EmptyLicensePlate = Error.Empty(className, "LicensePlate", "License plate");
    public static Error MinLengthExceeded = Error.TooShort(className, "LicensePlate", LicensePlate.MinLicensePlateLength, "License plate");
    public static Error MaxLengthExceeded = Error.TooLong(className, "LicensePlate", LicensePlate.MaxLicensePlateLength, "License plate");
    public static Error InvalidLicensePlate = Error.Invalid(className, "LicensePlate", "License plate");
}
