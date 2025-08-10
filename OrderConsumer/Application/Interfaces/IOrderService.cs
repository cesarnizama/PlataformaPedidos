
using System.Net.Sockets;
using Application.Dtos;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IOrderService
    {
        Task<Guid> CreateAsync(string NumeroPedido, string NroDocumento, 
            string TipoDocumento, string NomCliente, string userReg, List<PedidoDetalle> pedidos);
        Task<OrderResponse?> GetByIdAsync(Guid orderId);

        Task<bool> UpdateEstAsync(Guid idPedido, int estadoCola, string userModifi);
        Task<bool> UpdateEstPedidoAsync(Guid idPedido, string estado, string userModifi);

    }
}
