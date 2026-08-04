using MechanicShop.Domain.Common.Primitives;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.Entities.Vehicles;
using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Customers;

public class Customer : BaseEntity
{
    private readonly List<Vehicle> _vehicles = new();

    public PersonName Name { get; private set; } = null!;
    public PhoneNumber Phone { get; private set; } = null!;
    public string Email { get; private set;  } = null!;
    public IReadOnlyCollection<Vehicle> Vehicles => _vehicles.AsReadOnly();

    private Customer() { }

    private Customer(PersonName name, PhoneNumber phone, string email, List<Vehicle> vehicles)
    {
        Name = name;
        Phone = phone;
        Email = email;
        
        if (vehicles is not null && vehicles.Count > 0)
        {
            _vehicles.AddRange(vehicles);
        }    
    }

    public static Result<Customer> Create(PersonName name, PhoneNumber phone, string email, List<Vehicle> vehicles)
    {
        // if (name is null)
        //     return CustomerErrors.NullName;

        // if (phone is null)
        //     return CustomerErrors.NullPhone;

        // if (string.IsNullOrWhiteSpace(email))
        //     return CustomerErrors.EmptyEmail;

        return new Customer(name, phone, email.Trim().ToLower(), vehicles);
    }

    public void AddVehicle(Vehicle vehicle)
    {
        if (vehicle is null) return;
        
        _vehicles.Add(vehicle);
    }
}
