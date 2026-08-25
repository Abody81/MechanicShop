namespace MechanicShop.Domain.Common.Primitives;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }

    protected BaseEntity()
    {
        Id = Guid.CreateVersion7();
    }
}
