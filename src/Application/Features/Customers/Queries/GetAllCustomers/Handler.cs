using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Results;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Queries.GetAllCustomers;

public class Handler(IAppDbContext dbContext): IQueryHandler<GetAllCustomersQuery, Result<IEnumerable<CustomerDTO>>>
{
    public async ValueTask<Result<IEnumerable<CustomerDTO>>> Handle(GetAllCustomersQuery query, CancellationToken cancellationToken)
    {
        var customers = await dbContext.Customers
            .AsNoTracking()
            .Include(c => c.Vehicles)
            .ToListAsync(cancellationToken);
        
        var dtos = customers.Select(c => c.ToDTO());

        return Result<IEnumerable<CustomerDTO>>.Success(dtos);
    }

}