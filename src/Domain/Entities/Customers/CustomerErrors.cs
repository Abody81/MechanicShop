using MechanicShop.Domain.Results;

namespace Domain.Entities.Customers;

public static class CustomerErrors
{
    public const string ClassName = "Customer";

    public static Error InvalidCustomerData = Error.Invalid(ClassName, "Data", "Customer data");
    public static Error EmptyVehicle = Error.Empty(ClassName, "Vehicle", "Vehicle");
    public static Error EmptyPhoneNumber = Error.Empty(ClassName, "PhoneNumber", "Phone number");
    public static Error EmptyName = Error.Empty(ClassName, "Name", "Name");
    public static Error EmptyEmail = Error.Empty(ClassName, "Email", "Email");

    public static Error VehicleNotFound(Guid VehicleId) => Error.NotFoundWM(ClassName, "Vehicle", "Customer doesn't has vehicle with this id",
    new Dictionary<string, object> { { "VehicleId", VehicleId } });
}
