using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using MechanicShop.Domain.Results;
using MechanicShop.Domain.ValueObjects.Email;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using Domain.Entities.Customers;

namespace MechanicShop.Domain.UnitTests.Entities.Customers;

public class CustomerTest
{
    [Fact]
    public void Create_Customer_SuccessTest()
    {
        // Given
        var nameResult = PersonName.Create("John", "Doe");
        var phoneResult = PhoneNumber.Create("1234567890");
        var emailResult = Email.Create("john.doe@example.com");

        // create a list of vehicles

        var vehicleSpecResult1 = VehicleSpecification.Create("Toyota", "Camry", 2020);
        var licensePlateResult1 = LicensePlate.Create("ABC1234");

        var vehicleSpecResult2 = VehicleSpecification.Create("Honda", "Civic", 2019);
        var licensePlateResult2 = LicensePlate.Create("XYZ5678");

        var vehiclesData = new List<VehicleDraft>
        {
            new (vehicleSpecResult1.Value, licensePlateResult1.Value),
            new (vehicleSpecResult2.Value, licensePlateResult2.Value),
        };

        // When
        var result = Customer.Create(nameResult.Value, phoneResult.Value, emailResult.Value, vehiclesData);

        // Then
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(nameResult.Value, result.Value.Name);
        Assert.Equal(phoneResult.Value, result.Value.Phone);
        Assert.Equal(emailResult.Value, result.Value.Email);
        Assert.Equal(vehiclesData.Count, result.Value.Vehicles.Count);
    }
    
    [Fact]
    public void Update_Customer_SuccessTest()
    {
        // Given
        var customer = CreateCustomerWithVehicles(2);
        var vehicles = customer.Vehicles.ToList();

        var newName = PersonName.Create("Jane", "Smith").Value;
        var newPhone = PhoneNumber.Create("0987654321").Value;
        var newEmail = Email.Create("jane.smith@example.com").Value;

        var newDrafts = vehicles
        .Select((vehicle, index) => new VehicleDraft(
            VehicleSpecification.Create("Honda", $"New-{index}", (short)(2021 + index)).Value,
            LicensePlate.Create($"NEW-{index}").Value,
            vehicle.Id))
        .ToList();

        // When
        var result = customer.Update(newName, newPhone, newEmail, newDrafts);

        // Then
        Assert.True(result.IsSuccess, DescribeErrors(result));

        Assert.Equal(newName, customer.Name);
        Assert.Equal(newPhone, customer.Phone);
        Assert.Equal(newEmail, customer.Email);

        Assert.Equal(2, customer.Vehicles.Count);
        Assert.Equal(
            vehicles.Select(v => v.Id).OrderBy(id => id),
            customer.Vehicles.Select(v => v.Id).OrderBy(id => id));

        Assert.All(customer.Vehicles, vehicle =>
        {
            Assert.Equal("Honda", vehicle.VehicleSpecification.Make);
            Assert.StartsWith("New-", vehicle.VehicleSpecification.Model);
            Assert.StartsWith("NEW-", vehicle.LicensePlate.Value);
        });
    }

    [Fact]
    public void Update_Customer_AddsNewVehicleAndPrunesOmitted_SuccessTest()
    {
        // Given
        var customer = CreateCustomerWithVehicles(3);

        var keepVehicle = customer.Vehicles.ElementAt(1);
        var prunedIds = customer.Vehicles
        .Where(v => v.Id != keepVehicle.Id)
        .Select(v => v.Id)
        .ToList();

        var newDrafts = new List<VehicleDraft>
        {
            new (VehicleSpecification.Create("Mazda", "CX5", 2021).Value,
                 LicensePlate.Create("KEEP-11").Value,
                 keepVehicle.Id),

            new (VehicleSpecification.Create("BYD", "N10", (short)DateTime.Now.Year).Value,
                 LicensePlate.Create("NEW-99").Value)
        };

        // When
        var result = customer.Update(NewName(), NewPhone(), NewEmail(), newDrafts);

        // Then
        Assert.True(result.IsSuccess, DescribeErrors(result));

        Assert.Equal(2, customer.Vehicles.Count);
        Assert.Contains(keepVehicle.Id, customer.Vehicles.Select(v => v.Id));
        Assert.DoesNotContain(customer.Vehicles, v => prunedIds.Contains(v.Id));

        var addedVehicle = Assert.Single(customer.Vehicles, v => v.VehicleSpecification.Make == "BYD");

        Assert.NotEqual(Guid.Empty, addedVehicle.Id);
        Assert.Equal("N10", addedVehicle.VehicleSpecification.Model);
        Assert.Equal("NEW-99", addedVehicle.LicensePlate.Value);

        var updatedVehicle = Assert.Single(customer.Vehicles, v => v.Id == keepVehicle.Id);

        Assert.Equal("Mazda", updatedVehicle.VehicleSpecification.Make);
        Assert.Equal("KEEP-11", updatedVehicle.LicensePlate.Value);
    }

    [Fact]
    public void Update_Customer_NullArguments_FailureTest()
    {
        // Given
        var customer = CreateCustomerWithVehicles(1);
        var name = NewName();
        var phone = NewPhone();
        var email = NewEmail();

        var drafts = customer.Vehicles
        .Select(v => new VehicleDraft(v.VehicleSpecification, v.LicensePlate, v.Id))
        .ToList();

        // When + Then
        Assert.Equal(CustomerErrors.EmptyName, customer.Update(null!, phone, email, drafts).Errors[0]);
        Assert.Equal(CustomerErrors.EmptyPhoneNumber, customer.Update(name, null!, email, drafts).Errors[0]);
        Assert.Equal(CustomerErrors.EmptyEmail, customer.Update(name, phone, null!, drafts).Errors[0]);
        Assert.Equal(CustomerErrors.InvalidCustomerData, customer.Update(name, phone, email, []).Errors[0]);
        Assert.Equal(CustomerErrors.InvalidCustomerData, customer.Update(name, phone, email, null!).Errors[0]);
    }

    [Fact]
    public void Update_Customer_AggregatesNullArgumentErrors_FailureTest()
    {
        // Given
        var customer = CreateCustomerWithVehicles(1);

        var drafts = customer.Vehicles
        .Select(v => new VehicleDraft(v.VehicleSpecification, v.LicensePlate, v.Id))
        .ToList();

        // When
        var result = customer.Update(null!, null!, null!, drafts);

        // Then
        Assert.True(result.IsFailure);

        var errorCodes = result.Errors.Select(e => e.ErrorCode).ToList();

        Assert.Equal(3, errorCodes.Count);
        Assert.Contains(CustomerErrors.EmptyName.ErrorCode, errorCodes);
        Assert.Contains(CustomerErrors.EmptyPhoneNumber.ErrorCode, errorCodes);
        Assert.Contains(CustomerErrors.EmptyEmail.ErrorCode, errorCodes);
    }

    [Fact]
    public void Update_Customer_UnknownVehicleId_FailureTest()
    {
        // Given
        var customer = CreateCustomerWithVehicles(2);

        var unknownVehicleId = Guid.CreateVersion7();

        var drafts = new List<VehicleDraft>
        {
            new (VehicleSpecification.Create("Toyota", "Camry", 2020).Value,
                 LicensePlate.Create("UNK-123").Value,
                 unknownVehicleId)
        };

        // When
        var result = customer.Update(NewName(), NewPhone(), NewEmail(), drafts);

        // Then
        Assert.True(result.IsFailure);

        var error = Assert.Single(result.Errors);

        Assert.Equal(ErrorType.NotFound, error.ErrorType);
        Assert.Equal(CustomerErrors.VehicleNotFound(unknownVehicleId).ErrorCode, error.ErrorCode);
        Assert.Equal(unknownVehicleId, Assert.IsType<Guid>(error.Metadata!["VehicleId"]));
    }

    [Fact]
    public void Update_Customer_NullSpecificationOrLicensePlate_FailureTest()
    {
        // Given
        var customer = CreateCustomerWithVehicles(1);

        // When + Then
        var nullSpecification = customer.Update(NewName(), NewPhone(), NewEmail(),
        [
            new(null!, LicensePlate.Create("AAA-111").Value)
        ]);

        Assert.Equal(VehicleErrors.InvalidSpecification, Assert.Single(nullSpecification.Errors));

        var nullLicensePlate = customer.Update(NewName(), NewPhone(), NewEmail(),
        [
            new(VehicleSpecification.Create("Toyota", "Camry", 2020).Value, null!)
        ]);

        Assert.Equal(VehicleErrors.InvalidLicensePlate, Assert.Single(nullLicensePlate.Errors));
    }

    [Fact]
    public void Update_Customer_ExistingVehicleWithNullSpecification_FailureTest()
    {
        // Given
        var customer = CreateCustomerWithVehicles(1);

        var vehicle = Assert.Single(customer.Vehicles);

        var drafts = new List<VehicleDraft>
        {
            new(null!, LicensePlate.Create("AAA-111").Value, vehicle.Id)
        };

        // When
        var result = customer.Update(NewName(), NewPhone(), NewEmail(), drafts);

        // Then
        // The null-specification pre-check only runs for drafts without a vehicle id,
        // so a known id + null specification falls through to Vehicle.Update and fails there.
        Assert.True(result.IsFailure);
        Assert.Equal(VehicleErrors.InvalidSpecification, Assert.Single(result.Errors));
    }

    [Fact]
    public void Update_Customer_Failure_DoesNotMutateVehicles_FailureTest()
    {
        // Given
        var customer = CreateCustomerWithVehicles(3);

        var originalName = customer.Name;
        var originalVehicleIds = customer.Vehicles.Select(v => v.Id).OrderBy(id => id).ToList();

        var keepVehicle = customer.Vehicles.First();
        var unknownVehicleId = Guid.CreateVersion7();

        var drafts = new List<VehicleDraft>
        {
            new (VehicleSpecification.Create("Mazda", "CX5", 2021).Value,
                 LicensePlate.Create("AAA-111").Value,
                 keepVehicle.Id),

            new (VehicleSpecification.Create("BYD", "N10", (short)DateTime.Now.Year).Value,
                 LicensePlate.Create("BBB-222").Value,
                 unknownVehicleId)
        };

        // When
        var result = customer.Update(NewName(), NewPhone(), NewEmail(), drafts);

        // Then
        Assert.True(result.IsFailure);
        Assert.Equal(CustomerErrors.VehicleNotFound(unknownVehicleId).ErrorCode, result.Errors[0].ErrorCode);

        Assert.Equal(originalName, customer.Name);
        Assert.Equal(originalVehicleIds, customer.Vehicles.Select(v => v.Id).OrderBy(id => id).ToList());
    }

    [Fact]
    public void Update_Customer_DuplicateVehicleIdInDraft_LastWriteWins()
    {
        // Given
        var customer = CreateCustomerWithVehicles(1);

        var vehicle = Assert.Single(customer.Vehicles);

        var drafts = new List<VehicleDraft>
        {
            new (VehicleSpecification.Create("Toyota", "First", 2020).Value,
                 LicensePlate.Create("AAA-111").Value,
                 vehicle.Id),

            new (VehicleSpecification.Create("Honda", "Second", 2021).Value,
                 LicensePlate.Create("BBB-222").Value,
                 vehicle.Id)
        };

        // When
        var result = customer.Update(NewName(), NewPhone(), NewEmail(), drafts);

        // Then
        // Characterisation test: the same id twice is not rejected, the last draft wins.
        Assert.True(result.IsSuccess, DescribeErrors(result));

        var updatedVehicle = Assert.Single(customer.Vehicles);

        Assert.Equal("Honda", updatedVehicle.VehicleSpecification.Make);
        Assert.Equal("Second", updatedVehicle.VehicleSpecification.Model);
        Assert.Equal("BBB-222", updatedVehicle.LicensePlate.Value);
    }

    private static Customer CreateCustomerWithVehicles(int vehiclesCount)
    {
        var drafts = new List<VehicleDraft>();

        for (int index = 0; index < vehiclesCount; index++)
        {
            drafts.Add(new VehicleDraft(
            VehicleSpecification.Create("Toyota", $"Model{index}", (short)(2020 + index)).Value,
            LicensePlate.Create($"PLATE-{index}").Value));
        }

        return Customer.Create(NewName(), NewPhone(), NewEmail(), drafts).Value;
    }

    private static PersonName NewName() => PersonName.Create("John", "Doe").Value;

    private static PhoneNumber NewPhone() => PhoneNumber.Create("1234567890").Value;

    private static Email NewEmail() => Email.Create("john.doe@example.com").Value;

    private static string DescribeErrors(Result result)
    => string.Join(" | ", result.Errors.Select(e => $"{e.ErrorType}:{e.ErrorCode}"));
}
