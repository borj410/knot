using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Interfaces.REST.Resources;

namespace KnotBackend.users.Interfaces.REST.Transform
{
    public static class UserCustomerResourceFromEntityAssembler
    {
        public static UserCustomerResource ToResourceFromEntity(UserCustomer entity)
        {
            if (entity == null)
            {
                return null;
            }
            
            return new UserCustomerResource(
                entity.Id,
                entity.Display,
                entity.Username,
                entity.Email,
                entity.Icon,
                entity.Phrase,
                entity.Subscription.ToString(),
                entity.Capital
            );
        }
    }
}