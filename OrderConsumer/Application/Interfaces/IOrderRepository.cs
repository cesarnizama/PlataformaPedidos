using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IOrderRepository
    {
        Task CreateAsync(Pedido order);
        

        Task<Pedido?> GetByIdAsync(Guid orderId);

        Task<bool> UpdateEstAsync(Guid idPedido, int estadoCola, string userModifi);
        Task<bool> UpdateEstPedidoAsync(Guid idPedido, string estado, string userModifi);


    }
}
