
using Application.Interfaces;
using Domain.Entities;
using MongoDB.Driver;

namespace Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IMongoCollection<Pedido> _collection;

        public OrderRepository(MongoDbContext context)
        {
            _collection = context.Pedidos;
        }

        public async Task CreateAsync(Pedido order)
        {
            await _collection.InsertOneAsync(order);
        }

        public async Task<bool> UpdateEstAsync(Guid idPedido, int estadoCola,string userModifi)
        {
            var filtro = Builders<Pedido>.Filter.Eq(p => p.Id, idPedido);
            var actualizacion = Builders<Pedido>.Update
                .Set(p => p.EstadoCola, estadoCola)
                .Set(p => p.FechaModificacion, DateTime.UtcNow)
                .Set(p => p.UsuModificacion, userModifi);


            var  resultado = await _collection.UpdateOneAsync(filtro, actualizacion);
            return resultado.ModifiedCount > 0;
        }
        public async Task<bool> UpdateEstPedidoAsync(Guid idPedido, string estado, string userModifi)
        {
            var filtro = Builders<Pedido>.Filter.Eq(p => p.Id, idPedido);
            var actualizacion = Builders<Pedido>.Update
                .Set(p => p.EstPedido, estado)
                .Set(p => p.FechaModificacion, DateTime.UtcNow)
                .Set(p => p.UsuModificacion, userModifi);


            var resultado = await _collection.UpdateOneAsync(filtro, actualizacion);
            return resultado.ModifiedCount > 0;
        }



        public async Task<Pedido?> GetByIdAsync(Guid orderId)
        {
            return await _collection.Find(o => o.Id == orderId).FirstOrDefaultAsync();
        }
    }
}
