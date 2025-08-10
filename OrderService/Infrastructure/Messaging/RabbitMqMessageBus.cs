

using System.Text.Json;
using System.Text;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace Infrastructure.Messaging
{
    public class RabbitMqMessageBus : IMessageBus
    {
        private readonly ConnectionFactory _connectionFactory;
        private IConnection _connection;
        private IChannel _channel;

        public RabbitMqMessageBus(IConfiguration configuracion)
        {
            _connectionFactory = new ConnectionFactory()
            {
                HostName = configuracion["RabbitMQ:Host"]!,
                UserName = configuracion["RabbitMQ:Username"]!,
                Password = configuracion["RabbitMQ:Password"]!
            };
        }
        public async Task PublishAsync(string topic, object message)
        {
            if (_connection == null || !_connection.IsOpen)
            {
                _connection = await _connectionFactory.CreateConnectionAsync();
            }

            _channel ??= await _connection.CreateChannelAsync();

            // Declaración del Exchange
            await _channel.ExchangeDeclareAsync(exchange: topic, type: ExchangeType.Fanout, durable: true, autoDelete: false);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));


            var properties = new BasicProperties
            {
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent
            };

            // Publicación del mensaje
            await _channel.BasicPublishAsync(
                exchange: topic,
                routingKey: "",
                mandatory: false,
                basicProperties: properties,
                body: body
            );
        }
    }
}
