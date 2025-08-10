using System.Text;
using System.Text.Json;

using Application.Events;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Infrastructure.Messaging
{
    public class OrderPublishedRabbitMqConsumer
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ConnectionFactory _connectionFactory;
        private IConnection _connection;
        private IChannel _channel;


        public OrderPublishedRabbitMqConsumer(IConfiguration configuration, IServiceScopeFactory scopeFactory)
        {
            _connectionFactory = new ConnectionFactory()
            {
                HostName = configuration["RabbitMQ:Host"]!,
                UserName = configuration["RabbitMQ:Username"]!,
                Password = configuration["RabbitMQ:Password"]!
            };
            _scopeFactory = scopeFactory;
        }

        public async Task StartAsync(string topic, string queueName)
        {
            if (_connection == null || !_connection.IsOpen)
            {
                _connection = await _connectionFactory.CreateConnectionAsync();
            }

            _channel ??= await _connection.CreateChannelAsync();

            // Declaración del Exchange
            await _channel.ExchangeDeclareAsync(exchange: topic, type: ExchangeType.Fanout, durable: true, autoDelete: false);

            // Declaremos la cola
            await _channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false);

            // Asociando la cola con el Exchange
            await _channel.QueueBindAsync(queue: queueName, exchange: topic, routingKey: "");

            Console.WriteLine("Inicializando");

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

                    //var service = scope.ServiceProvider.GetRequiredService<IEventInventoryService>();




                    var body = ea.Body.ToArray();
                    var jsonStr = Encoding.UTF8.GetString(body);

                    //var eventPublished = JsonSerializer.Deserialize<dynamic>(jsonStr);
                    var eventPublished = JsonSerializer.Deserialize<OrderPublishedNotification>(jsonStr);

                    if (eventPublished != null)
                    //if (!string.IsNullOrEmpty(jsonStr))
                    {

                        

                        Console.WriteLine($"Mensaje Leido en la cola {queueName}");
                        Console.WriteLine($"Evento leido {eventPublished.OrderId}");

                        await _channel.BasicAckAsync(ea.DeliveryTag, false);
                        await orderService.UpdateEstAsync(eventPublished.OrderId, 2, "UserEAI");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al leer el mensaje {ex.Message}");
                }

            };

            await _channel.BasicConsumeAsync(queueName, autoAck: false, consumer);

            Console.WriteLine("Esperando mensajes nuevos .....");
        }

    }
}
