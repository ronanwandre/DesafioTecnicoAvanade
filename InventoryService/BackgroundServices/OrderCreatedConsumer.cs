using InventoryService.Data;           // Para InventoryDbContext
using Microsoft.Extensions.Hosting;    // Para BackgroundService
using Microsoft.Extensions.DependencyInjection; // Para CreateScope e GetRequiredService
using Microsoft.Extensions.Configuration; // Para IConfiguration
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Shared.Messages;                 // Para OrderCreatedEvent

public class OrderCreatedConsumer : BackgroundService
{
    private readonly IServiceProvider _provider;
    private IConnection _connection;
    private IModel _channel;
    public OrderCreatedConsumer(IConfiguration cfg, IServiceProvider provider)
    {
        _provider = provider;
        var factory = new ConnectionFactory() { HostName = cfg["RabbitMQ:Host"] ?? "rabbitmq" };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare("ecommerce.orders", ExchangeType.Topic, durable:true);
        _channel.QueueDeclare("inventory.order-created-queue", durable:true, exclusive:false, autoDelete:false);
        _channel.QueueBind("inventory.order-created-queue","ecommerce.orders","order.created");
    }
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (s, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);
            var ev = JsonSerializer.Deserialize<Shared.Messages.OrderCreatedEvent>(json);
            if (ev != null)
            {
                using var scope = _provider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
                // idempotência simples: poderia checar tabela de processed messages
                foreach(var item in ev.Items)
                {
                    var prod = await db.Products.FindAsync(item.ProductId);
                    if (prod != null)
                    {
                        prod.Quantity -= item.Quantity;
                    }
                }
                await db.SaveChangesAsync();
            }
            _channel.BasicAck(ea.DeliveryTag, false);
        };
        _channel.BasicConsume("inventory.order-created-queue", autoAck:false, consumer);
        return Task.CompletedTask;
    }
}
