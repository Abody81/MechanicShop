using MechanicShop.Domain.Results;
using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

namespace MechanicShop.Application.Features.Customers;

public static class CustomerAppErrors
{
    public const string ClassName = "Customer";

    public static Error InvalidId = Error.Invalid(ClassName, "Id", "Customer id");
    public static Error CustomerNotFound = Error.NotFound(ClassName, "Customer", "Customer");
    public static Error EmailAlreadyExist = Error.AlreadyExist(ClassName, "Email", "Email");
    public static Error PhoneNumberAlreadyExist = Error.AlreadyExist(ClassName, "PhoneNumber", "Phone number");
    public static Error LicensePlateAlreadyExist(IEnumerable<LicensePlate> licensePlates)
    => Error.AlreadyExist(ClassName, "LicensePlate", "License plate", new() { { "licensePlate", licensePlates } });

    public static Error LicensePlateDuplicated = new(ErrorType.AlreadyExists,
    $"{ClassName}.LicensePlate.Duplicated", "You can't enter two car with the same license plate");
}
