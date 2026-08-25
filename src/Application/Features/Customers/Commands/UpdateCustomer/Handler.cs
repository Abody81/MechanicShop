using System.Data.Common;
using System.IO.Pipelines;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Results;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public class Handler(IAppDbContext dbContext) : CustomerCommandHelper(dbContext), ICommandHandler<UpdateCustomerCommand, Result>
{
    public async ValueTask<Result> Handle(UpdateCustomerCommand command, CancellationToken cancellationToken)
    {
        // var nameResult = PersonName.Create(command.FirstName, command.LastName);
        // if (nameResult.IsFailure) return nameResult.Errors;

        // var phoenNumebrResult = await this.CreateAndCheckPhoneNumberIsUniqueAsync(command.PhoneNumber, cancellationToken);
        // if (phoenNumebrResult.IsFailure) return phoenNumebrResult.Errors;

        // var emailResult = await this.CreateAndCheckEmailIsUniqueAsync(command.Email, cancellationToken);
        // if (emailResult.IsFailure) return emailResult.Errors;

        // var licensePlatesResult = await CreateAndCheckLicensePlatesUniqueAsync(command.vehiclesDto, cancellationToken);

        // // Customer.Create(nameResult.Value,
        // // phoenNumebrResult.Value,
        // // emailResult.Value,
        // // )

        throw new NotImplementedException();
    }

    private async Task<Result<PhoneNumber>> CreateAndCheckPhoneNumberIsUniqueAsync(
        Guid CustomerId, string rawPhoenNumber, CancellationToken cancellationToken)
    {
        var phoneNumberResult = PhoneNumber.Create(rawPhoenNumber);
        if (phoneNumberResult.IsFailure)
            return phoneNumberResult;

        bool isExist = await dbContext.Customers
        .AnyAsync(c => c.Id != CustomerId && rawPhoenNumber == c.Phone.Value, cancellationToken);

        if (isExist)
            return CustomerAppErrors.PhoneNumberAlreadyExist;

        return phoneNumberResult;
    }
}
