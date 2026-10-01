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
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(make))
            errors.Add(VehicleSpecificationErrors.EmptyMake);

        if (string.IsNullOrWhiteSpace(model))
            errors.Add( VehicleSpecificationErrors.EmptyModel);

        // return
        if (errors.Any()) return errors;

        make = make.Trim();
        model = model.Trim();

        if (make.Length > MaxMakeNameLength)
            errors.Add(VehicleSpecificationErrors.ExceededMaxLengthMake);

        if (model.Length > MaxModelNameLength)
            errors.Add( VehicleSpecificationErrors.ExceededMaxLengthModel);

        // return
        if (errors.Any()) return errors;

        
        if (!make.Any(char.IsLetter))
            errors.Add(VehicleSpecificationErrors.InvalidMake);

        if (!MakeModelRegex.IsMatch(make))
            errors.Add( VehicleSpecificationErrors.InvalidMake);

        // Invalid model
        if (!model.Any(char.IsLetter))
            errors.Add( VehicleSpecificationErrors.InvalidModel);

        if (!MakeModelRegex.IsMatch(model))
            errors.Add( VehicleSpecificationErrors.InvalidModel);

        // Invalid year
        if (year < MinCarYearDate || year > DateTime.Now.Year + 1)
            errors.Add( VehicleSpecificationErrors.InvalidYear);

        if (errors.Any()) return errors;

        return new VehicleSpecification(make, model, year);
    }
}
