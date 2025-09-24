using OrderService.Models;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OrderService.Services
{
    public class RabbitMqPublisher
    {
        private readonly string _hostname = "localhost";
        private readonly string _queueName = "orders";
        private readonly string _notificationQueueName = "order_notifications";

        public async Task PublishNotificationAsync(int customerId, string message)
        {
            var factory = new ConnectionFactory { HostName = _hostname };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: _notificationQueueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            var notification = new NotificationMessage
            {
                CustomerId = customerId,
                Message = message
            };

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(notification));

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: _notificationQueueName,
                body: body
            );
        }

        // If you need a synchronous version
        public void PublishNotification(int customerId, string message)
        {
            PublishNotificationAsync(customerId, message).GetAwaiter().GetResult();
        }
    }
}