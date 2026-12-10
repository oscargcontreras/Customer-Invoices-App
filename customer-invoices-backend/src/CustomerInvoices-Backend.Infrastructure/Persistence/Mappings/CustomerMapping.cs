using CustomerInvoices_Backend.Domain.Entities;
using MongoDB.Bson.Serialization;

namespace CustomerInvoices_Backend.Infrastructure.Persistence.Mappings
{
    internal static class CustomerMapping
    {
        public static void Register()
        {
            if (BsonClassMap.IsClassMapRegistered(typeof(Customer)))
            {
                return;
            }

            BsonClassMap.RegisterClassMap<Customer>(map =>
            {
                map.SetIgnoreExtraElements(true);
                map.MapIdMember(c => c.Id);
                map.MapMember(c => c.Name).SetElementName("name").SetIsRequired(true);
                map.MapMember(c => c.Email).SetElementName("email");
                map.MapMember(c => c.CreatedAt).SetElementName("createdAt");
                map.MapMember(c => c.UpdatedAt).SetElementName("updatedAt");
            });
        }
    }
}
