using Application.Events;
using Application.Interfaces;
using MassTransit;

namespace Infrastructure.Consumers
{
    public class OrderPublisherConsumer: IConsumer<OrderPublishedNotification>
    {
        private readonly IOrderService _orderService;


        public OrderPublisherConsumer(IOrderService orderService)
        {
            _orderService = orderService;
        }
        public async Task Consume(ConsumeContext<OrderPublishedNotification> context)
        {
            var message = context.Message;

            // Llamada al método UpdateEstAsync
            await _orderService.UpdateEstAsync(message.OrderId, 2, "UserMassTransit");            
            Console.WriteLine($"Mensaje consumido MassTransit: {message.OrderId}");
        }
    }
}
