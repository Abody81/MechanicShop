using MechanicShop.Domain.Common.Primitives;
using MechanicShop.Domain.Entities.Vehicles.ValueObjects;
using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Vehicles;

public class Vehicle : BaseEntity
{
    public VehicleSpecification VehicleSpecification { get; } = null!;
    public LicensePlate LicensePlate { get; } = null!;

    private Vehicle() { }

    private Vehicle(VehicleSpecification vehicleSpecification, LicensePlate licensePlate)
    {
        VehicleSpecification = vehicleSpecification;
        LicensePlate = licensePlate;
    }

    public static Result<Vehicle> Create(VehicleSpecification vehicleSpecification, LicensePlate licensePlate)
    {
        return new Vehicle(vehicleSpecification, licensePlate);
    }
}
