namespace MechanicShop.Domain.Entities.Vehicles.ValueObjects;

public sealed record class VehicleSpecification
{
    public const short MaxMakeNameLength = 40;
    public const short MaxModelNameLength = 50;
    public const short MinCarYearDate = 1930;

    public string Make { get; }
    public string Model { get; }
    public int Year { get; }

    private VehicleSpecification(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
    }

}
