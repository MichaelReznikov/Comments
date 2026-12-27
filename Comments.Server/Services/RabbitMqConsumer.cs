using Comments.Server.Interfaces;
using Comments.Server.Models;
using Comments.Server.ViewModel;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace Comments.Server.Services
{
    public class RabbitMqConsumer : BackgroundService
    {
        private readonly IConnection _connection;
        private readonly IServiceScopeFactory _scopeFactory;

        public RabbitMqConsumer(IConnection connection, IServiceScopeFactory scopeFactory)
        {
            _connection = connection;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var _commentService = scope.ServiceProvider.GetRequiredService<ICommentService>();

            var channel = await _connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: "messages_queue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            await channel.BasicQosAsync(
                prefetchSize: 0,
                prefetchCount: 1,
                global: false
            );

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (_, ea) =>
            {
                try
                {
                    var message = Encoding.UTF8.GetString(ea.Body.ToArray());

                    Console.WriteLine($"Получено сообщение: {message}");

                    var result = await _commentService.AddComment(JsonSerializer.Deserialize<CommentViewModel>(message) ?? new CommentViewModel());

                    await channel.BasicAckAsync(
                        ea.DeliveryTag,
                        multiple: false
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);

                    await channel.BasicNackAsync(
                        ea.DeliveryTag,
                        multiple: false,
                        requeue: false
                    );
                }
            };

            await channel.BasicConsumeAsync(
                queue: "messages_queue",
                autoAck: false,
                consumer: consumer
            );

            try
            {
                await Task.Delay(
                    Timeout.Infinite,
                    stoppingToken
                );
            }
            catch (OperationCanceledException)
            {

            }

            await channel.CloseAsync();
            await channel.DisposeAsync();
        }
    }
}
