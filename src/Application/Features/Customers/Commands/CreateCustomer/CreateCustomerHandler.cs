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

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public class CreateCustomerHandler(IAppDbContext dbContext) : ICommandHandler<CreateCustomerCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        var errors = new List<Error>();

        var personNameResult = PersonName.Create(command.FirstName, command.LastName);
        if (personNameResult.IsFailure) errors.AddRange(personNameResult.Errors);

        var emailResult = Email.Create(command.Email);
        if (emailResult.IsFailure) errors.AddRange(emailResult.Errors);

        var phoneNumberResult = PhoneNumber.Create(command.Phone);
        if (phoneNumberResult.IsFailure) errors.AddRange(phoneNumberResult.Errors);

        List<VehicleDraft> vehiclesDraft = [];

        foreach (var vehicle in command.CreateVehiclesCommand)
        {
            var vehicleSpecificationResult = VehicleSpecification.Create(vehicle.Make, vehicle.Model, (short)vehicle.Year);
            if (vehicleSpecificationResult.IsFailure) errors.AddRange(vehicleSpecificationResult.Errors);

            var licensePlatesResult = LicensePlate.Create(vehicle.LicensePlate);
            if (licensePlatesResult.IsFailure) errors.AddRange(licensePlatesResult.Errors);

            if (vehicleSpecificationResult.IsSuccess && licensePlatesResult.IsSuccess)
            {
                vehiclesDraft.Add(new VehicleDraft(
                vehicleSpecificationResult.Value,
                licensePlatesResult.Value));
            }
        }

        // return   
        if (errors.Count > 0) return errors;


        var checkLicensePlatesIsUniqueResult = await CheckLicensePlatesIsUniqueAsync(vehiclesDraft, cancellationToken);
        if (checkLicensePlatesIsUniqueResult.IsFailure) return checkLicensePlatesIsUniqueResult.Errors;

        var checkEmailIsUniqueAsyncResult = await CheckEmailIsUniqueAsync(command.Email, cancellationToken);
        if (checkEmailIsUniqueAsyncResult.IsFailure) return checkEmailIsUniqueAsyncResult.Errors;

        var checkPhoneNumberIsUniqueAsync = await CheckPhoneNumberIsUniqueAsync(command.Phone, cancellationToken);
        if (checkPhoneNumberIsUniqueAsync.IsFailure) return checkPhoneNumberIsUniqueAsync.Errors;


        var createCustomerResult = Customer.Create(personNameResult.Value,
        phoneNumberResult.Value,
        emailResult.Value,
        vehiclesDraft);

        if (createCustomerResult.IsFailure)
            return createCustomerResult.Errors;

        dbContext.Customers.Add(createCustomerResult.Value);

        await dbContext.SaveChangesAsync(cancellationToken);

        return createCustomerResult.Value.Id;
    }

    private async Task<Result> CheckEmailIsUniqueAsync(string rawEmail, CancellationToken cancellationToken)
    {
        bool isExist = await dbContext.Customers
            .AnyAsync(c => c.Email.Value == rawEmail, cancellationToken);

        if (isExist)
            return CustomerAppErrors.EmailAlreadyExist;

        return Result.Success();
    }

    private async Task<Result> CheckPhoneNumberIsUniqueAsync(string rawPhoneNumber, CancellationToken cancellationToken)
    {
        bool isExist = await dbContext.Customers
        .AnyAsync(c => c.Phone.Value == rawPhoneNumber, cancellationToken);

        if (isExist)
            return CustomerAppErrors.PhoneNumberAlreadyExist;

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

        var licensePlatesExist = await dbContext.Vehicles
            .Where(v => licensePlates.Contains(v.LicensePlate.Value))
            .Select(v => v.LicensePlate)
            .ToListAsync(cancellationToken);

        if (licensePlatesExist.Count > 0)
            return CustomerAppErrors.LicensePlateAlreadyExist(licensePlatesExist.Select(v => v.Value));

        return Result.Success();
    }

    private static Result<List<VehicleSpecification>> CreateVehicleSpecifications
    (IEnumerable<CreateVehicleCommand> vehicleList)
    {
        List<VehicleSpecification> specifications = [];

        foreach (var Vehicle in vehicleList)
        {
            var specResult = VehicleSpecification.Create(Vehicle.Make, Vehicle.Model, (short)Vehicle.Year);
            if (specResult.IsFailure) return specResult.Errors;

            specifications.Add(specResult.Value);
        }

        return specifications;
    }
}
