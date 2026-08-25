using MechanicShop.Application.Features.Customers.Commands.CreateCustomer;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Results;
using Mediator;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand
(
    string FirstName,
    string LastName,
    string Phone,
    string Email,
    IEnumerable<CreateVehicleCommand> VehiclesDto
    
) : ICommand<Result<Guid>>;