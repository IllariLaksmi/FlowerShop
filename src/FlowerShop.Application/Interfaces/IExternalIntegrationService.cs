using FlowerShop.Domain.Entities;

namespace FlowerShop.Application.Interfaces;

public interface IExternalIntegrationService
{
    Task<bool> SyncProductAsync(Product product);
    Task<bool> SyncOrderAsync(Order order);
    Task<bool> UpdateInventoryAsync(Product product);
    Task<string?> GetChannelOrderIdAsync(string externalOrderId, string channel);
    Task<bool> SendOrderNotificationAsync(Order order, string channel);
}
