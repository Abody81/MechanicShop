using MechanicShop.Domain.Entities.Customers;

namespace MechanicShop.Application.Features.Customers.DTOs;

public record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Phone,
    string Email,
    IEnumerable<VehicleDto> VehicleDtos
);

public static class CustomerMappingExtensions
{
    public static CustomerDto ToDto(this Customer customer)
    {
        return new CustomerDto(
            Id: customer.Id,
            FirstName: customer.Name.FirstName,
            LastName: customer.Name.LastName,
            FullName: $"{customer.Name.FirstName} {customer.Name.LastName}",
            Phone: customer.Phone.Value,
            Email: customer.Email.Value,
            VehicleDtos: customer.Vehicles.Select(v => v.ToDto())
        );
    }
}