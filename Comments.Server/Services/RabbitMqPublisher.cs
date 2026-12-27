using Comments.Server.ViewModel;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Comments.Server.Services
{
    public class RabbitMqPublisher
    {
        private readonly IConnection _connection;

        public RabbitMqPublisher(IConnection connection)
        {
            _connection = connection;
        }

        public async Task PublishAsync(CommentViewModel message)
        {
            await using var channel =
                await _connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: "messages_queue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            var properties = new BasicProperties
            {
                Persistent = true
            };

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: "messages_queue",
                mandatory: true,
                basicProperties: properties,
                body: body
            );
        }
    }
}
