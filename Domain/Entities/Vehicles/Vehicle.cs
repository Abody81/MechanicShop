using MechanicShop.Domain.Common.Primitives;

namespace MechanicShop.Domain.Entities.Vehicles;

public class Vehicle : BaseEntity
{
    public string Make {get;} = null!;
}
