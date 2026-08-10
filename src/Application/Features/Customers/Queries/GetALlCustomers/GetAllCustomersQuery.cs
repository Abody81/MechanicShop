using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Results;
using Mediator;

namespace MechanicShop.Application.Features.Customers.Queries.GetALlCustomers;

public record class GetAllCustomersQuery() : IQuery<Result<IEnumerable<CustomerDto>>>;

