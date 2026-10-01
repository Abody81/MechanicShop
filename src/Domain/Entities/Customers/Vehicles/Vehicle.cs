using MechanicShop.Domain.Common.Primitives;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Customers.Vehicles;

public class Vehicle : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public VehicleSpecification VehicleSpecification { get; private set; } = null!;
    public LicensePlate LicensePlate { get; private set; } = null!;

    public Customer Customer { get; private set; } = null!;

    private Vehicle() { }

    private Vehicle(Guid customerId, VehicleSpecification vehicleSpecification, LicensePlate licensePlate)
    {
        CustomerId = customerId;
        VehicleSpecification = vehicleSpecification;
        LicensePlate = licensePlate;
    }

    internal static Result<Vehicle> Create(Guid customerId, VehicleSpecification vehicleSpecification, LicensePlate licensePlate)
    {
        if (customerId == Guid.Empty) return VehicleErrors.InvalidId;
        if (vehicleSpecification == null) return VehicleErrors.InvalidSpecification;
        if (licensePlate == null) return VehicleErrors.InvalidLicensePlate;

        return new Vehicle(customerId, vehicleSpecification, licensePlate);
    }

    internal Result Update(VehicleSpecification vehicleSpecification, LicensePlate licensePlate)
    {
        if (vehicleSpecification == null) return VehicleErrors.InvalidSpecification;
        if (licensePlate == null) return VehicleErrors.InvalidLicensePlate;

        VehicleSpecification = vehicleSpecification;
        LicensePlate = licensePlate;

        return Result.Success();
    }
}