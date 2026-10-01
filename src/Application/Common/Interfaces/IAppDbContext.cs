using Microsoft.EntityFrameworkCore;
using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Entities.Customers.Vehicles;

namespace MechanicShop.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Customer> Customers {get;}
    DbSet<Vehicle> Vehicles {get;}

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
