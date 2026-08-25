using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

public static class VehicleSpecificationErrors
{
    public const string className = "VehicleSpecification";

    public static Error EmptyMake = Error.Empty(className, "Make", "Make");
    public static Error EmptyModel = Error.Empty(className, "Model", "Model");

    public static Error ExceededMaxLengthMake = Error.TooLong(className, "Make", VehicleSpecification.MaxMakeNameLength, "Make");
    public static Error ExceededMaxLengthModel = Error.TooLong(className, "Model", VehicleSpecification.MaxModelNameLength, "Model");

    public static Error InvalidMake = Error.Invalid(className, "Make", "Make");
    public static Error InvalidModel = Error.Invalid(className, "Model", "Model");

    // Year
    public static Error InvalidYear = Error.Invalid(className, "Year", "Year");

}
