using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Results;
using Mediator;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomerById;

public record class GetCustomerByIdQuery(Guid Id) : IQuery<Result<CustomerDTO>>;

