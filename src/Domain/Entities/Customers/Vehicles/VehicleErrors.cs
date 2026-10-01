using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Customers.Vehicles;

public static class VehicleErrors
{
    public const string ClassName = "Vehicle";

    public static Error InvalidId = Error.Invalid(ClassName, "Id", "Customer id");

    public static Error InvalidVehicleData = Error.Invalid(ClassName, "Vehicle", "Vehicle");
    public static Error InvalidSpecification = Error.Invalid(ClassName, "Specification", "Specification");
    public static Error InvalidLicensePlate = Error.Invalid(ClassName, "LicensePlate", "License plate");
}
