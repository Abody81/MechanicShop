using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Results;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Queries.GetAllCustomers;

public class Handler(IAppDbContext dbContext): IQueryHandler<GetAllCustomersQuery, Result<IEnumerable<CustomerDto>>>
{
    public async ValueTask<Result<IEnumerable<CustomerDto>>> Handle(GetAllCustomersQuery query, CancellationToken cancellationToken)
    {
        var customers = await dbContext.Customers
            .AsNoTracking()
            .Include(c => c.Vehicles)
            .ToListAsync(cancellationToken);
        
        var dtos = customers.Select(c => c.ToDto());

        return Result<IEnumerable<CustomerDto>>.Success(dtos);
    }

}