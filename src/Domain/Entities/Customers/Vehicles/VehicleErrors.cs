using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Customers.Vehicles;

public static class VehicleErrors
{
    public const string ClassName = "Vehicle";

    public static Error InvlidId = Error.Invalid(ClassName, "CustomerId", "Customer id");
}
