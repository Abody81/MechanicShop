using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Results;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomerById;

public class Handler(IAppDbContext dbContext) : IQueryHandler<GetCustomerByIdQuery, Result<CustomerDto>>
{
    public async ValueTask<Result<CustomerDto>> Handle(GetCustomerByIdQuery query, CancellationToken cancellationToken)
    {
        if (query.Id == Guid.Empty)
            return CustomerAppErrors.InvalidId;

        var customer = await dbContext.Customers.AsNoTracking()
        .Include(v => v.Vehicles)
        .SingleOrDefaultAsync(c => c.Id == query.Id, cancellationToken);

        if (customer is null)
            return CustomerAppErrors.CustomerNotFound;            

        return customer.ToDto();
    }
}