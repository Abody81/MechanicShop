using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Customers.Vehicles;

public static class VehicleErrors
{
    public const string ClassName = "Vehicle";

    public static Error InvalidId = Error.Invalid(ClassName, "Id", "Customer id");
}
