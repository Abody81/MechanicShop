using MechanicShop.Domain.Entities.Customers;

namespace MechanicShop.Application.Features.Customers.DTOs;

public record CustomerDTO(
    Guid Id,
    string FirstName,
    string LastName,
    string Phone,
    string Email,
    List<VehicleDTO> VehiclesDto
);

public static class CustomerMappingExtensions
{
    public static CustomerDTO ToDTO(this Customer customer)
    {
        return new CustomerDTO(
            Id: customer.Id,
            FirstName: customer.Name.FirstName,
            LastName: customer.Name.LastName,
            Phone: customer.Phone.Value,
            Email: customer.Email.Value,
            VehiclesDto: [.. customer.Vehicles.Select(v => v.ToDto())]
        );
    }
}