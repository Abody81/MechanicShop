using System.Text.RegularExpressions;
using MechanicShop.Domain.Results;

namespace MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

public sealed record class VehicleSpecification
{
    public const short MaxMakeNameLength = 40;
    public const short MaxModelNameLength = 50;
    public const short MinCarYearDate = 1930;

    public static readonly Regex MakeModelRegex = new(@"^[a-zA-Z0-9\s\-\.]+$", RegexOptions.Compiled);

    public string Make { get; } = null!;
    public string Model { get; } = null!;
    public short Year { get; }

    private VehicleSpecification() { }

    private VehicleSpecification(string make, string model, short year)
    {
        Make = make;
        Model = model;
        Year = year;
    }

    public static Result<VehicleSpecification> Create(string make, string model, short year)
    {
        if (string.IsNullOrWhiteSpace(make))
            return VehicleSpecificationErrors.EmptyMake;

        if (string.IsNullOrWhiteSpace(model))
            return VehicleSpecificationErrors.EmptyModel;

        make = make.Trim();
        model = model.Trim();

        if (make.Length > MaxMakeNameLength)
            return VehicleSpecificationErrors.ExceededMaxLengthMake;

        if (model.Length > MaxModelNameLength)
            return VehicleSpecificationErrors.ExceededMaxLengthModel;

        // Invalid make
        if (!make.Any(char.IsLetter))
            return VehicleSpecificationErrors.InvalidMake;

        if (!MakeModelRegex.IsMatch(make))
            return VehicleSpecificationErrors.InvalidMake;

        // Invalid model
        if (!model.Any(char.IsLetter))
            return VehicleSpecificationErrors.InvalidModel;

        if (!MakeModelRegex.IsMatch(model))
            return VehicleSpecificationErrors.InvalidModel;

        // Invalid year
        if (year < MinCarYearDate || year > DateTime.Now.Year + 1)
            return VehicleSpecificationErrors.InvalidYear;

        return new VehicleSpecification(make, model, year);
    }
}
