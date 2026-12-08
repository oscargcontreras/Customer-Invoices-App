using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;

namespace CustomerInvoices_Backend.Infrastructure.Persistence.Mappings
{
    internal static class MongoMappings
    {
        private static readonly object Lock = new();
        private static bool _registered;

        public static void Register()
        {
            lock (Lock)
            {
                if (_registered)
                {
                    return;
                }

                ConventionRegistry.Register(
                    "CustomerInvoicesConventions",
                    new ConventionPack
                    {
                        new CamelCaseElementNameConvention(),
                        new IgnoreExtraElementsConvention(true),
                        new EnumRepresentationConvention(BsonType.String)
                    },
                    _ => true);

                BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

                CustomerMapping.Register();
                InvoiceMapping.Register();

                _registered = true;
            }
        }
    }
}
