using MechanicShop.Domain.Results;

namespace MechanicShop.Application.Common.Interfaces;

public interface IValidator<in TRequest>
{
    IEnumerable<Error> Validate(TRequest request);
}