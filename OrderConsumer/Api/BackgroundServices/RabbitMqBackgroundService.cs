using Infrastructure.Messaging;

namespace Api.BackgroundServices
{
    public class RabbitMqBackgroundService : BackgroundService
    {
        private readonly OrderPublishedRabbitMqConsumer _consumer;

        public RabbitMqBackgroundService(OrderPublishedRabbitMqConsumer consumer)
        {
            _consumer = consumer;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("Inicializando el Background Service de Rabbit MQ");
            await _consumer.StartAsync("pedido.creado.fanout", "pedido.creado.queue");
            await _consumer.StartAsync("pedido.creado.fanout", "cola.demo.01");
        }
    }
}
