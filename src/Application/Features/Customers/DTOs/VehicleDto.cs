using MechanicShop.Domain.Entities.Customers.Vehicles;

namespace MechanicShop.Application.Features.Customers.DTOs;

public record class VehicleDto(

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
            Make: vehicle.VehicleSpecification.Make,
            Model: vehicle.VehicleSpecification.Model,
            Year: vehicle.VehicleSpecification.Year,
            LicensePlate: vehicle.LicensePlate.Value
        );
    }
}