
using Application.Events;
using Application.Interfaces;
using MediatR;

namespace Infrastructure.Messaging
{
    public class OrderPublishedHandler : INotificationHandler<OrderPublishedNotification>
    {
        private readonly IMessageBus _messageBus;
        public OrderPublishedHandler(IMessageBus messageBus)
        {
            _messageBus = messageBus;
        }
        public async Task Handle(OrderPublishedNotification notification, CancellationToken cancellationToken)
        {
            // Logica adicional o validaciones
            await _messageBus.PublishAsync("pedido.creado.fanout", notification);
            

            //await _messageBus.PublishAsync("events.published.fanout", notification);
        }
    }
}
