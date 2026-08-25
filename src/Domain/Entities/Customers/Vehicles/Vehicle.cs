using MechanicShop.Domain.Common.Primitives;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Customers.Vehicles;

public class Vehicle : BaseEntity
{
    public Guid CustomerId { get; }
    public VehicleSpecification VehicleSpecification { get; private set; } = null!;
    public LicensePlate LicensePlate { get; private set; } = null!;

    public Customer Customer { get; private set; } = null!;

    private Vehicle() { }

    private Vehicle(Guid custonmerId, VehicleSpecification vehicleSpecification, LicensePlate licensePlate)
    {
        CustomerId = custonmerId;
        VehicleSpecification = vehicleSpecification;
        LicensePlate = licensePlate;
    }

    public static Result<Vehicle> Create(Guid custonmerId, VehicleSpecification vehicleSpecification, LicensePlate licensePlate)
    {
        if (custonmerId == Guid.Empty)
            return VehicleErrors.InvlidId;

        return new Vehicle(custonmerId, vehicleSpecification, licensePlate);
    }
}

public sealed record InitialVehicleData(
    VehicleSpecification Specification,
    LicensePlate LicensePlate
);