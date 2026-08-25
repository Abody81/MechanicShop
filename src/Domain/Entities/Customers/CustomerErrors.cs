using MechanicShop.Domain.Results;

namespace Domain.Entities.Customers;

public static class CustomerErrors
{
    public const string ClassName = "Customer";

    public static Error InvalidCustomerData = Error.Invalid(ClassName, "Data", "Customer data");
}
