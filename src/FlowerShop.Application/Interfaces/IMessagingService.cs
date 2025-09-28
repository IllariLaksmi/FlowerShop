namespace FlowerShop.Application.Interfaces;

public interface IMessagingService
{
    Task PublishAsync<T>(T message, string? routingKey = null) where T : class;
    Task SubscribeAsync<T>(Func<T, Task> handler, string? routingKey = null) where T : class;
}
