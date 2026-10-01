using MechanicShop.Domain.Results;
using Mediator;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand
(
    string FirstName,
    string LastName,
    string Phone,
    string Email,
    IEnumerable<CreateVehicleCommand> CreateVehiclesCommand
    
) : ICommand<Result<Guid>>;