namespace BookingSystem.Domain.Common;

//las entidad de negocio llevan business_id
public interface ITenantOwned
{
    Guid BusinessId
    {
        get;
    }
}
