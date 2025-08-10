using Application.Interfaces;
using Domain.Entities;
using MongoDB.Driver;
using static MassTransit.ValidationResultExtensions;

namespace Infrastructure.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly IMongoCollection<Pedido> _collection;
        public TicketRepository(MongoDbContext context)
        {
            _collection = context.Pedidos;
        }
        public async Task ReservedAsync(string numeroPedido, int estadoCola, string userModifi)
        {
            var filtro = Builders<Pedido>.Filter.Eq(p => p.NumeroPedido, numeroPedido);
            var actualizacion = Builders<Pedido>.Update
                .Set(p => p.EstadoCola, estadoCola)
                .Set(p => p.FechaModificacion, DateTime.UtcNow)
                .Set(p => p.UsuModificacion, userModifi);


            var resultado = await _collection.UpdateOneAsync(filtro, actualizacion);
            if (resultado.ModifiedCount == 0)
            {
                throw new Exception("Ocurrio un error al reservar, sin disponibilidad");
            }
        }
    }
}
