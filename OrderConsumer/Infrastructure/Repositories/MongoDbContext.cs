using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;

namespace Infrastructure.Repositories
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {

            if (settings.Value == null)
            {
                throw new ArgumentException(nameof(settings));
            }

            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);

            var conventionPack = new ConventionPack
            {
                new EnumRepresentationConvention(MongoDB.Bson.BsonType.String)
            };
            ConventionRegistry.Register("EnumAsString", conventionPack, t => true);
        }

        public IMongoCollection<Pedido> Pedidos => _database.GetCollection<Pedido>("Pedidos");

        
    }
}
