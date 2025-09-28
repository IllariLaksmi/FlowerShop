using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using FlowerShop.Application.Interfaces;

namespace FlowerShop.Infrastructure.Messaging;

public class RabbitMQService : IMessagingService, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQService> _logger;
    private readonly string _exchangeName;

    public RabbitMQService(IConnection connection, ILogger<RabbitMQService> logger, string exchangeName = "flowershop")
    {
        _connection = connection;
        _channel = _connection.CreateModel();
        _logger = logger;
        _exchangeName = exchangeName;

        // Declare exchange
        _channel.ExchangeDeclare(_exchangeName, ExchangeType.Topic, durable: true);
    }

    public async Task PublishAsync<T>(T message, string? routingKey = null) where T : class
    {
        try
        {
            var messageName = typeof(T).Name;
            var key = routingKey ?? messageName.ToLower();
            
            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = Guid.NewGuid().ToString();
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

            _channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: key,
                basicProperties: properties,
                body: body);

            _logger.LogInformation("Published message {MessageType} with routing key {RoutingKey}", messageName, key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message {MessageType}", typeof(T).Name);
            throw;
        }
    }

    public async Task SubscribeAsync<T>(Func<T, Task> handler, string? routingKey = null) where T : class
    {
        try
        {
            var messageName = typeof(T).Name;
            var key = routingKey ?? messageName.ToLower();
            var queueName = $"{_exchangeName}.{key}";

            // Declare queue
            _channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueBind(queueName, _exchangeName, key);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);
                    var message = JsonSerializer.Deserialize<T>(json);

                    if (message != null)
                    {
                        await handler(message);
                        _channel.BasicAck(ea.DeliveryTag, false);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to deserialize message of type {MessageType}", messageName);
                        _channel.BasicNack(ea.DeliveryTag, false, false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message {MessageType}", messageName);
                    _channel.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(queueName, autoAck: false, consumer);
            _logger.LogInformation("Subscribed to {MessageType} with routing key {RoutingKey}", messageName, key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to subscribe to {MessageType}", typeof(T).Name);
            throw;
        }
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }
}
