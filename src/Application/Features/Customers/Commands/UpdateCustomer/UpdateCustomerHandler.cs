using System.Net.Http.Headers;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using MechanicShop.Domain.Results;
using MechanicShop.Domain.ValueObjects.Email;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public class UpdateCustomerHandler(IAppDbContext dbContext) : ICommandHandler<UpdateCustomerCommand, Result>
{
    public async ValueTask<Result> Handle(UpdateCustomerCommand command, CancellationToken cancellationToken)
    {
        var errors = new List<Error>();

        var nameResult = PersonName.Create(command.FirstName, command.LastName);
        if (nameResult.IsFailure) errors.AddRange(nameResult.Errors);

        var phoneResult = PhoneNumber.Create(command.PhoneNumber);
        if (phoneResult.IsFailure) errors.AddRange(phoneResult.Errors);

        var emailResult = Email.Create(command.Email);
        if (emailResult.IsFailure) errors.AddRange(emailResult.Errors);

        List<VehicleDraft> vehiclesDraft = [];

        foreach (var vehicle in command.UpdateVehiclesCommand)
        {
            var vehicleSpecificationResult = VehicleSpecification.Create(vehicle.Make, vehicle.Model, (short)vehicle.Year);
            if (vehicleSpecificationResult.IsFailure) errors.AddRange(vehicleSpecificationResult.Errors);

            var licensePlatesResult = LicensePlate.Create(vehicle.LicensePlate);
            if (licensePlatesResult.IsFailure) errors.AddRange(licensePlatesResult.Errors);

            if (vehicleSpecificationResult.IsSuccess && licensePlatesResult.IsSuccess)
            {
                vehiclesDraft.Add(new VehicleDraft(
                vehicleSpecificationResult.Value,
                licensePlatesResult.Value,
                vehicle.VehicleId));
            }
        }

        // return   
        if (errors.Count > 0) return errors;


        var checkPhoneNumberIsUniqueResult = await CheckPhoneNumberIsUniqueAsync(command.CustomerId, command.PhoneNumber, cancellationToken);
        if (checkPhoneNumberIsUniqueResult.IsFailure) return checkPhoneNumberIsUniqueResult.Errors;

        var checkLicensePlatesUniqueResult = await CheckLicensePlatesIsUniqueAsync(vehiclesDraft, cancellationToken);
        if (checkLicensePlatesUniqueResult.IsFailure) return checkLicensePlatesUniqueResult.Errors;

        var checkEmailIsUniqueAsyncResult = await CheckEmailIsUniqueAsync(command.CustomerId, command.Email, cancellationToken);
        if (checkEmailIsUniqueAsyncResult.IsFailure) return checkEmailIsUniqueAsyncResult.Errors;


        var customer = await dbContext.Customers.Include(c => c.Vehicles)
        .SingleOrDefaultAsync(c => c.Id == command.CustomerId, cancellationToken);

        if (customer is null) return CustomerAppErrors.InvalidId;

        var updateResult = customer.Update(nameResult.Value,
            phoneResult.Value,
            emailResult.Value,
            vehiclesDraft);

        if (updateResult.IsFailure) return updateResult.Errors;

        int result = await dbContext.SaveChangesAsync(cancellationToken);

        if (result > 0) 
            return Result.Success();
        else 
            return CustomerAppErrors.DatabaseFailure;
    }

    private async Task<Result> CheckPhoneNumberIsUniqueAsync(
        Guid CustomerId, string rawPhoneNumber, CancellationToken cancellationToken)
    {
        bool isExist = await dbContext.Customers
        .AnyAsync(c => c.Id != CustomerId && rawPhoneNumber == c.Phone.Value, cancellationToken);

        if (isExist)
            return CustomerAppErrors.PhoneNumberAlreadyExist;

        return Result.Success();
    }

    private async Task<Result> CheckEmailIsUniqueAsync(
        Guid customerId, string rawEmail, CancellationToken cancellationToken)
    {
        bool isExist = await dbContext.Customers
        .AnyAsync(c => c.Id != customerId && rawEmail == c.Email.Value, cancellationToken);

        if (isExist)
            return CustomerAppErrors.EmailAlreadyExist;

        return Result.Success();
    }

    private async Task<Result> CheckLicensePlatesIsUniqueAsync
    (IEnumerable<VehicleDraft> vehiclesDraft, CancellationToken cancellationToken)
    {
        List<string> licensePlates = [];

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var vehicle in vehiclesDraft)
        {
            if (!seen.Add(vehicle.LicensePlate.Value))
                return CustomerAppErrors.LicensePlateDuplicated;

            licensePlates.Add(vehicle.LicensePlate.Value);
        }

        var vehicleIds = vehiclesDraft
        .Where(v => v.VehicleId.HasValue)
        .Select(v => v.VehicleId!.Value)
        .ToList();

        var licensePlatesExist = await dbContext.Vehicles
            .Where(v => licensePlates.Contains(v.LicensePlate.Value) && !vehicleIds.Contains(v.Id))
            .Select(v => v.LicensePlate)
            .ToListAsync(cancellationToken);

        if (licensePlatesExist.Count > 0)
            return CustomerAppErrors.LicensePlateAlreadyExist(licensePlatesExist.Select(v => v.Value));

        return Result.Success();
    }


}
