using MechanicShop.Domain.Common.Primitives;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Results;
using MechanicShop.Domain.ValueObjects.Email;
using Domain.Entities.Customers;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

namespace MechanicShop.Domain.Entities.Customers;

public sealed class Customer : BaseEntity
{
    private readonly List<Vehicle> _vehicles = new();

    public PersonName Name { get; private set; } = null!;
    public PhoneNumber Phone { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public IReadOnlyCollection<Vehicle> Vehicles => _vehicles;

    private Customer() { }

    private Customer(PersonName name, PhoneNumber phone, Email email)
    {
        Name = name;
        Phone = phone;
        Email = email;
    }

    public static Result<Customer> Create(PersonName name, PhoneNumber phone, Email email, IEnumerable<VehicleDraft> vehiclesData)
    {
        var errors = new List<Error>();

        if (name is null) errors.Add(CustomerErrors.EmptyName);
        if (phone is null) errors.Add(CustomerErrors.EmptyPhoneNumber);
        if (email is null) errors.Add(CustomerErrors.EmptyEmail);
        if (vehiclesData is null || !vehiclesData.Any()) errors.Add(CustomerErrors.InvalidCustomerData);

        if (errors.Any()) return errors;

        Customer customer = new Customer(name!, phone!, email!);

        var AddVehiclesResult = customer.AddVehicles(vehiclesData!);
        if (AddVehiclesResult.IsFailure) return AddVehiclesResult.Errors;

        return customer;
    }

    public Result Update(PersonName newName, PhoneNumber newPhone, Email newEmail, IEnumerable<VehicleDraft> vehiclesDraft)
    {
        var errors = new List<Error>();

        if (newName is null) errors.Add(CustomerErrors.EmptyName);
        if (newPhone is null) errors.Add(CustomerErrors.EmptyPhoneNumber);
        if (newEmail is null) errors.Add(CustomerErrors.EmptyEmail);
        if (vehiclesDraft is null || !vehiclesDraft.Any()) errors.Add(CustomerErrors.InvalidCustomerData);

        if (errors.Count != 0) return errors;

        var updateVehicleResult = VehicleUpsertParts(vehiclesDraft!);
        if (updateVehicleResult.IsFailure) return updateVehicleResult.Errors;

        Name = newName!;
        Phone = newPhone!;
        Email = newEmail!;

        return Result.Success();
    }

    public Result AddVehicles(IEnumerable<VehicleDraft> vehicleData)
    {
        var newVehicles = new List<Vehicle>();

        foreach (var Data in vehicleData)
        {
            if (Data == null) return VehicleErrors.InvalidVehicleData;

            var VehicleResult = Vehicle.Create(this.Id, Data.Specification, Data.LicensePlate);

            if (VehicleResult.IsFailure)
                return VehicleResult.Errors;

            newVehicles.Add(VehicleResult.Value);
        }

        _vehicles.AddRange(newVehicles);

        return Result.Success();
    }

    private void RemoveVehicles(IEnumerable<Guid> vehiclesId)
    {
        _vehicles.RemoveAll(v => vehiclesId.Contains(v.Id));
    }

    private Result VehicleUpsertParts(IEnumerable<VehicleDraft> vehiclesDraft)
    {
        var incomingIdsList = vehiclesDraft
            .Where(d => d.VehicleId.HasValue)
            .Select(d => d.VehicleId!.Value)
            .ToList();

        foreach (var id in incomingIdsList)
        {
            if (!_vehicles.Any(v => v.Id == id))
                return CustomerErrors.VehicleNotFound(id);
        }
        
        foreach (var draft in vehiclesDraft.Where(d => d.VehicleId is null))
        {
            if (draft.Specification is null) return VehicleErrors.InvalidSpecification;
            if (draft.LicensePlate is null) return VehicleErrors.InvalidLicensePlate;
        }

        _vehicles.RemoveAll(v => !incomingIdsList.Contains(v.Id));

        var newVehicles = new List<Vehicle>();

        foreach (var draft in vehiclesDraft)
        {
            if (draft.VehicleId is null)
            {
                var createResult = Vehicle.Create(this.Id, draft.Specification, draft.LicensePlate);
                if (createResult.IsFailure) return createResult.Errors;
                newVehicles.Add(createResult.Value);
            }
            else
            {
                var existing = _vehicles.First(v => v.Id == draft.VehicleId.Value);
                var updateResult = existing.Update(draft.Specification, draft.LicensePlate);
                if (updateResult.IsFailure) return updateResult.Errors;
            }
        }

        _vehicles.AddRange(newVehicles);
        return Result.Success();
    }

}

public sealed record VehicleDraft(VehicleSpecification Specification, LicensePlate LicensePlate, Guid? VehicleId = null);
