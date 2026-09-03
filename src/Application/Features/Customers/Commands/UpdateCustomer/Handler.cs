using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using MechanicShop.Domain.Results;
using MechanicShop.Domain.ValueObjects.Email;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public class Handler(IAppDbContext dbContext) : ICommandHandler<UpdateCustomerCommand, Result>
{
    public async ValueTask<Result> Handle(UpdateCustomerCommand command, CancellationToken cancellationToken)
    {
        var nameResult = PersonName.Create(command.FirstName, command.LastName);
        if (nameResult.IsFailure) return nameResult.Errors;

        var phoneResult = PhoneNumber.Create(command.PhoneNumber);
        if (phoneResult.IsFailure) return phoneResult.Errors;

        var emailResult = Email.Create(command.Email);
        if (emailResult.IsFailure) return emailResult.Errors;

        //IEnumerable<Vehicle> vehiclesResult = Vehicle.Create(command.CustomerId);

        foreach (var vehicle in command.VehiclesCommand)
        {
            var vehicleSpecificationResult = VehicleSpecification.Create(vehicle.Make, vehicle.Model, (short)vehicle.Year);
            if (vehicleSpecificationResult.IsFailure) return vehicleSpecificationResult.Errors;

            var licensePlateResult = LicensePlate.Create(vehicle.LicensePlate);
            if (licensePlateResult.IsFailure) return licensePlateResult.Errors;

            var vehicleResult = Vehicle.Create(command.CustomerId,
            vehicleSpecificationResult.Value,
            licensePlateResult.Value);
        }

        // var phoneNumberResult = await CreateAndCheckPhoneNumberIsUniqueAsync(command.CustomerId ,command.PhoneNumber, cancellationToken);
        // if (phoneNumberResult.IsFailure) return phoneNumberResult.Errors;

        // var emailResult = await CreateAndCheckEmailIsUniqueAsync(command.CustomerId ,command.Email, cancellationToken);
        // if (emailResult.IsFailure) return emailResult.Errors;

        return Result.Success();
    }

    private async Task<Result<PhoneNumber>> CreateAndCheckPhoneNumberIsUniqueAsync(
        Guid CustomerId, string rawPhoneNumber, CancellationToken cancellationToken)
    {
        var phoneNumberResult = PhoneNumber.Create(rawPhoneNumber);
        if (phoneNumberResult.IsFailure)
            return phoneNumberResult;

        bool isExist = await dbContext.Customers
        .AnyAsync(c => c.Id != CustomerId && phoneNumberResult.Value == c.Phone, cancellationToken);

        if (isExist)
            return CustomerAppErrors.PhoneNumberAlreadyExist;

        return phoneNumberResult;
    }

    private async Task<Result<Email>> CreateAndCheckEmailIsUniqueAsync(Guid customerId, string rowEmail, CancellationToken cancellationToken)
    {
        var EmailResult = Email.Create(rowEmail);
        if (EmailResult.IsFailure) return EmailResult.Errors;

        bool isExist = await dbContext.Customers
        .AnyAsync(c => c.Id != customerId && EmailResult.Value == c.Email, cancellationToken);

        if (isExist)
            return CustomerAppErrors.EmailAlreadyExist;

        return EmailResult;
    }


}
