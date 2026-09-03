using System.Net;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.DTOs;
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

public class Handler(IAppDbContext dbContext) : ICommandHandler<CreateCustomerCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        var personNameResult = PersonName.Create(command.FirstName, command.LastName);
        if (personNameResult.IsFailure) return personNameResult.Errors;

        var emailResult = await CreateAndCheckEmailIsUniqueAsync(command.Email, cancellationToken);
        if (emailResult.IsFailure) return emailResult.Errors;

        var phoneNumberResult = await CreateAndCheckPhoneNumberIsUniqueAsync(command.Phone, cancellationToken);
        if (phoneNumberResult.IsFailure) return phoneNumberResult.Errors;

        var licensePlatesResult = await CreateAndCheckLicensePlatesUniqueAsync(command.VehiclesDto, cancellationToken);
        if (licensePlatesResult.IsFailure) return licensePlatesResult.Errors;

        var vehicleSpecificationsResult = CreateVehicleSpecifications(command.VehiclesDto);
        if (vehicleSpecificationsResult.IsFailure) return vehicleSpecificationsResult.Errors;

        List<InitialVehicleData> initialVehicleData = [];

        for (int i = 0; i < command.VehiclesDto.Count(); i++)
        {
            initialVehicleData.Add(new
            (
                vehicleSpecificationsResult.Value[i],
                licensePlatesResult.Value[i]
            ));
        }
 
        var createCustomerResult = Customer.Create(personNameResult.Value,
        phoneNumberResult.Value,
        emailResult.Value,
        initialVehicleData);

        if (createCustomerResult.IsFailure)
            return createCustomerResult.Errors;

        dbContext.Customers.Add(createCustomerResult.Value);

        await dbContext.SaveChangesAsync(cancellationToken);

        return createCustomerResult.Value.Id;
    }

    private async Task<Result<Email>> CreateAndCheckEmailIsUniqueAsync(string rawEmail, CancellationToken cancellationToken)
    {
        var emailResult = Email.Create(rawEmail);
        if (emailResult.IsFailure)
            return emailResult;

        bool isExist = await dbContext.Customers
            .AnyAsync(c => c.Email == emailResult.Value, cancellationToken);

        if (isExist)
            return CustomerAppErrors.EmailAlreadyExist;

        return emailResult;
    }

    private async Task<Result<PhoneNumber>> CreateAndCheckPhoneNumberIsUniqueAsync(string rawPhoneNumber, CancellationToken cancellationToken)
    {
        var phoneNumberResult = PhoneNumber.Create(rawPhoneNumber);
        if (phoneNumberResult.IsFailure)
            return phoneNumberResult;

        bool isExist = await dbContext.Customers
        .AnyAsync(c => c.Phone == phoneNumberResult.Value, cancellationToken);

        if (isExist)
            return CustomerAppErrors.PhoneNumberAlreadyExist;

        return phoneNumberResult;
    }

    private async Task<Result<List<LicensePlate>>> CreateAndCheckLicensePlatesUniqueAsync
    (IEnumerable<CreateVehicleCommand> vehicleList, CancellationToken cancellationToken)
    {
        List<LicensePlate> LicensePlates = [];
        
        var seen = new HashSet<string>();
        foreach (var vehicle in vehicleList)
        {
            if (!seen.Add(vehicle.LicensePlate))
                return CustomerAppErrors.LicensePlateDuplicated;

            var licensePlateResult = LicensePlate.Create(vehicle.LicensePlate);
            if (licensePlateResult.IsFailure)
                return licensePlateResult.Errors;

            LicensePlates.Add(licensePlateResult.Value);
        }

        var licensePlatesExist = await dbContext.Vehicles
            .Where(v => LicensePlates.Contains(v.LicensePlate))
            .Select(v => v.LicensePlate)
            .ToListAsync();

        if (licensePlatesExist.Any())
            return CustomerAppErrors.LicensePlateAlreadyExist(licensePlatesExist.Select(v => v.Value));

        return LicensePlates;
    }

    private Result<List<VehicleSpecification>> CreateVehicleSpecifications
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
