using System.Net.Sockets;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;


namespace Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;        
        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
            
        }
        public async Task<Guid> CreateAsync(string NumeroPedido, string NroDocumento, 
            string TipoDocumento, string NomCliente,string User, List<PedidoDetalle> pedidos)
        {
            var order = Pedido.Create(NumeroPedido, NroDocumento, TipoDocumento, NomCliente, "ACT", User, pedidos, 1);

            //Logica de la aplicacion y validaciones externas
            await _orderRepository.CreateAsync(order);


            
           


            return order.Id;
        }

        public async Task<bool> UpdateEstAsync(Guid idPedido, int estadoCola, string userModifi)
        {
            var order = await _orderRepository.UpdateEstAsync(idPedido,estadoCola, userModifi);
            return order;
        }

        public async Task<bool> UpdateEstPedidoAsync(Guid idPedido, string estado, string userModifi)
        {
            var order = await _orderRepository.UpdateEstPedidoAsync(idPedido, estado, userModifi);
            return order;
        }


        public async Task<OrderResponse?> GetByIdAsync(Guid orderId)
        {

            var order = await _orderRepository.GetByIdAsync(orderId);
            //if (order == null)
            //    return new InvalidOperationException($"La orden con ID {orderId} no existe");

            return new OrderResponse
            {
                IdPedido = order.Id,
                NumeroPedido = order.NumeroPedido,
                NroDocumento = order.NroDocumento,
                TipoDocumento = order.TipoDocumento,
                NomCliente = order.NomCliente,
                EstPedido = order.EstPedido,
                Fecharegistro = order.Fecharegistro,
                Details = order.Pedidos.Select(s => new OrderDetailResponse
                {
                    IdProducto = s.IdProducto,
                    Precio = s.Precio,
                    Cantidad = s.Cantidad
                }).ToList()
            };
        }
    }
}
