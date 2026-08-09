using MechanicShop.Domain.Common.Primitives;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Results;
using MechanicShop.Domain.ValueObjects.Email;

namespace MechanicShop.Domain.Entities.Customers;

public class Customer : BaseEntity
{
    private readonly List<Vehicle> _vehicles = new();

    public PersonName Name { get; private set; } = null!;
    public PhoneNumber Phone { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public IReadOnlyCollection<Vehicle> Vehicles => _vehicles.AsReadOnly();
    
    private Customer() { }

    private Customer(PersonName name, PhoneNumber phone, Email email)
    {
        Name = name;
        Phone = phone;
        Email = email;
    }

    public static Result<Customer> Create(PersonName name, PhoneNumber phone, Email email, IEnumerable<InitialVehicleData> vehiclesData)
    {
        Customer customer = new Customer(name, phone, email);

        var AddVehiclesResult = customer.AddVehicles(vehiclesData);
        if (AddVehiclesResult.IsFailure) return AddVehiclesResult.Errors;

        return customer;
    }

    private Result AddVehicles(IEnumerable<InitialVehicleData> vehicleData)
    {
        foreach (var Data in vehicleData)
        {
            var VehicleResult = Vehicle.Create(this.Id, Data.Specification, Data.LicensePlate);

            if (VehicleResult.IsFailure)
                return Result<IEnumerable<Vehicle>>.Failure(VehicleResult);

            _vehicles.Add(VehicleResult.Value);
        }

        return Result.Success();
    }
}

// private Customer(PersonName name, PhoneNumber phone, Email email, IEnumerable<Vehicle> vehicles)
    // {
    //     Name = name;
    //     Phone = phone;
    //     Email = email;
    //     _vehicles.AddRange(vehicles);
    // }