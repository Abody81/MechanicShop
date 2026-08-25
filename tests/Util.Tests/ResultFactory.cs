using MechanicShop.Domain.Results;

namespace MechanicShop.Util.Tests;

public static class ResultFactory
{
    public static string GetErrorCode(List<Error> errors)
    {
        return errors.Select(e => e.ErrorCode).Single();
    }
}
