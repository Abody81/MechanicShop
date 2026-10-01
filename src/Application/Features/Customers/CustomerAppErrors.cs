using MechanicShop.Domain.Results;
using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MechanicShop.Application.Features.Customers;

public static class CustomerAppErrors
{
    public const string ClassName = "Customer";

    public static Error InvalidId = Error.Invalid(ClassName, "Id", "Customer id");
    public static Error CustomerNotFound = Error.NotFound(ClassName, "Customer", "Customer");
    public static Error EmailAlreadyExist = Error.AlreadyExist(ClassName, "Email", "Email");
    public static Error PhoneNumberAlreadyExist = Error.AlreadyExist(ClassName, "PhoneNumber", "Phone number");

    public const string LicensePlateAlreadyExistCode = $"{ClassName}.LicensePlate.Exist";
    public static Error LicensePlateAlreadyExist(IEnumerable<string> licensePlates)
    => Error.AlreadyExist(LicensePlateAlreadyExistCode, "License plate", new Dictionary<string, object>() { { "licensePlate", licensePlates } });

    public static Error LicensePlateDuplicated = new(ErrorType.AlreadyExists,
    $"{ClassName}.LicensePlate.Duplicated", "You can't adding two car with the same license plate");
    
    public static readonly Error DatabaseFailure = new Error(ErrorType.InternalError, "DATABASE_FAILURE",
    "An internal error occurred in database.");
   
}
