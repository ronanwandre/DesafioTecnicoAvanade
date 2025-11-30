using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace OrderService.Services
{
    public class MessagePublisher
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public MessagePublisher(IConfiguration cfg)
        {
            var factory = new ConnectionFactory()
            {
                HostName = cfg["RabbitMQ:Host"] ?? "rabbitmq"
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Exchange durável
            _channel.ExchangeDeclare(
                exchange: "ecommerce.orders",
                type: ExchangeType.Topic,
                durable: true
            );
        }

        public void PublishOrderCreated(Shared.Messages.OrderCreatedEvent ev)
        {
            var json = JsonSerializer.Serialize(ev);
            var bytes = Encoding.UTF8.GetBytes(json);

            var props = _channel.CreateBasicProperties();
            props.Persistent = true;

            _channel.BasicPublish(
                exchange: "ecommerce.orders",
                routingKey: "order.created",
                basicProperties: props,
                body: bytes
            );
        }
    }
}
