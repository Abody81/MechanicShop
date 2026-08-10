using MechanicShop.Domain.Entities.Customers.Vehicles;

namespace MechanicShop.Application.Features.Customers.DTOs;

public record VehicleDto(
    Guid Id,
    string Make,
    string Model,
    int Year,
    string LicensePlate
);

public static class VehicleMappingExtensions
{
    public static VehicleDto ToDto(this Vehicle vehicle)
    {
        return new VehicleDto(
            Id: vehicle.Id,
            Make: vehicle.VehicleSpecification.Make,
            Model: vehicle.VehicleSpecification.Model,
            Year: vehicle.VehicleSpecification.Year,
            LicensePlate: vehicle.LicensePlate.Value
        );
    }
}