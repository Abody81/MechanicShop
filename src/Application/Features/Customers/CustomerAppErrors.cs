using MechanicShop.Domain.Results;
using MechanicShop.Domain.Entities.Customers;

namespace MechanicShop.Application.Features.Customers;

public static class CustomerAppErrors
{
    public const string ClassName = "Customer";

    public static Error InvalidId = Error.Invalid(ClassName, "Id", "Customer id");
    public static Error CustomerNotFound = Error.NotFound(ClassName, "Customer", "Customer");
}
