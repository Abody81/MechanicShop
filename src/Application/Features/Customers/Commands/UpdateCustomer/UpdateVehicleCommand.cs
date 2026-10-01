using System.ComponentModel;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public record class UpdateVehicleCommand(

    Guid? VehicleId,
    string Make,
    string Model,
    int Year,
    string LicensePlate

);
