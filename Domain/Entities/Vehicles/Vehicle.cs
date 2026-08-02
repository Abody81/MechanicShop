using MechanicShop.Domain.Common.Primitives;
using MechanicShop.Domain.Entities.Vehicles.ValueObjects;

namespace MechanicShop.Domain.Entities.Vehicles;

public class Vehicle : BaseEntity
{
    public VehicleSpecification vehicleSpecification {get;} = null!;

    
}
