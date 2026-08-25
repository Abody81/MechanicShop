namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public record class CreateVehicleCommand(

    string Make,
    string Model,
    int Year,
    string LicensePlate

);