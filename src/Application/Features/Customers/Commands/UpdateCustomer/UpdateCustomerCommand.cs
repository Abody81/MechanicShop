using MechanicShop.Domain.Results;
using Mediator;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public record class UpdateCustomerCommand(

    Guid CustomerId,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Email,
    IEnumerable<UpdateVehicleCommand> UpdateVehiclesCommand

) : ICommand<Result>;



