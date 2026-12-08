using CustomerInvoices_Backend.Domain.Entities;
using MongoDB.Bson.Serialization;

namespace CustomerInvoices_Backend.Infrastructure.Persistence.Mappings
{
    internal static class InvoiceMapping
    {
        public static void Register()
        {
            if (BsonClassMap.IsClassMapRegistered(typeof(Invoice)))
            {
                return;
            }

            BsonClassMap.RegisterClassMap<Invoice>(map =>
            {
                map.SetIgnoreExtraElements(true);
                map.MapIdMember(i => i.Id);
                map.MapMember(i => i.Status).SetElementName("status").SetIsRequired(true);
                map.MapMember(i => i.TotalAmount).SetElementName("totalAmount");
                map.MapMember(i => i.CustomerId).SetElementName("customerId");
                map.MapMember(i => i.CreatedAt).SetElementName("createdAt");
                map.MapMember(i => i.UpdatedAt).SetElementName("updatedAt");
            });
        }
    }
}
