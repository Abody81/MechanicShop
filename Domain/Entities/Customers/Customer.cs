using Domain.ValueObjects.Name;
using MechanicShop.Domain.Common.Primitives;
using MechanicShop.Domain.ValueObjects.PhoneNumber;

namespace MechanicShop.Domain.Entities.Customers;

public class Customer : BaseEntity
{
    public PersonName Name {get;} = null!;
    public PhoneNumber Phone {get;} = null!;
    public string Email {get;} = null!;
    
}
