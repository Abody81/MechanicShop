// using Domain.Entities.Customers;
// using MechanicShop.Application.Common.Interfaces;
// using MechanicShop.Domain.Entities.Customers;
// using MechanicShop.Domain.Entities.Customers.Vehicles;
// using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
// using MechanicShop.Domain.Results;
// using MechanicShop.Domain.ValueObjects.Email;
// using MechanicShop.Domain.ValueObjects.PersonName;
// using MechanicShop.Domain.ValueObjects.PhoneNumber;

// namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

// public class CreateCustomerValidator : IValidator<CreateCustomerCommand>
// {
//     public IEnumerable<Error> Validate(CreateCustomerCommand request)
//     {
//         var errors = new List<Error>();

//         if (string.IsNullOrWhiteSpace(request.FirstName))
//             errors.Add(PersonNameErrors.EmptyFirstName);

//         if (string.IsNullOrWhiteSpace(request.LastName))
//             errors.Add(PersonNameErrors.EmptyLastName);

//         if (string.IsNullOrWhiteSpace(request.Email))
//             errors.Add(EmailErrors.EmailEmpty);

//         if (string.IsNullOrWhiteSpace(request.Phone))
//             errors.Add(PhoneNumberErrors.EmptyPhoneNumber);

//         if (request.CreateVehiclesCommand == null || !request.CreateVehiclesCommand.Any())
//         {
//             errors.Add(CustomerErrors.EmptyVehicle);

//             return errors;  
//         }

//         else

//         foreach (var vehicle in request.CreateVehiclesCommand)
//         {
//             if (string.IsNullOrWhiteSpace(vehicle.Make))
//                 errors.Add(VehicleSpecificationErrors.EmptyMake);

//             if (string.IsNullOrWhiteSpace(vehicle.Model))
//                 errors.Add(VehicleSpecificationErrors.EmptyModel);

//             if (vehicle.Year < VehicleSpecification.MinCarYearDate || vehicle.Year > DateTime.Now.Year + 1)
//                 errors.Add(VehicleSpecificationErrors.InvalidYear);

//             if (string.IsNullOrWhiteSpace(vehicle.LicensePlate))
//                 errors.Add(LicensePlateErrors.EmptyLicensePlate);
//         }

//         return errors;
//     }
// }