

using System.Net.Sockets;
using Application.Dtos;
using Application.Events;
using Application.Interfaces;
using Domain.Entities;
using MassTransit;
using MassTransit.Transports;
using MediatR;

namespace Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        public readonly IPublisher _publisher;//mediatr

        private readonly ISendEndpointProvider _sendEndpointProvider;//MasTransit

        public OrderService(IOrderRepository orderRepository, 
            IPublisher publisher,
            ISendEndpointProvider sendEndpointProvider)
        {
            _orderRepository = orderRepository;
            _publisher = publisher;
            _sendEndpointProvider = sendEndpointProvider;
        }
        public async Task<Guid> CreateAsync(string NumeroPedido, string NroDocumento, 
            string TipoDocumento, string NomCliente,string User, List<PedidoDetalle> pedidos)
        {
            var order = Pedido.Create(NumeroPedido, NroDocumento, TipoDocumento, NomCliente, "ACT", User, pedidos, 1);

            //Logica de la aplicacion y validaciones externas
            await _orderRepository.CreateAsync(order);


            //Publicando_el_mensaje_Ini
            //publicar el mensaje con libreria propia de Rabbit
            var orderPublished = new OrderPublishedNotification
            {
                OrderId = order.Id,
                NumeroPedido = order.NumeroPedido,
                NroDocumento = order.NroDocumento,
                TipoDocumento = order.TipoDocumento,
                NomCliente = order.NomCliente,
                FechaPedido = order.Fecharegistro,
                Details = order.Pedidos.Select(s => new ItemDetailPublishedDto
                {
                    IdProducto = s.IdProducto,
                    Precio = s.Precio,
                    Cantidad = s.Cantidad
                }).ToList()
            };
            
            //await _publisher.Publish(orderPublished);
            //Publicando_el_mensaje_Fin


            // Publicar utilizando Mass Transit_Ini
            var endpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri("rabbitmq://localhost/pedido.creado.fanout"));
            await endpoint.Send(orderPublished);
            // Publicar utilizando Mass Transit_Fin




            //demo actualizar
            //var actualizado = await _orderRepository.UpdateEstAsync(order.Id, 2, "UserEAI");


            return order.Id;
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
        public async Task<bool> UpdateEstPedidoAsync(Guid idPedido, string estado, string userModifi)
        {
            var order = await _orderRepository.UpdateEstPedidoAsync(idPedido, estado, userModifi);
            return order;
        }
    }
}
