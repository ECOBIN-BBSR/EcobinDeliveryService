using EcobinDeliveryService.Repostiory.Entities;

namespace EcobinDeliveryService.Repostiory.Abstractions;

public interface IDeliveryRepository
{
    Task<Delivery?> GetByIdAsync(
        long id);

    Task<IReadOnlyList<Delivery>> GetBySellerIdAsync(
        long sellerId);

    Task<IReadOnlyList<Delivery>> GetByCollectorIdAsync(
        long collectorId);

    Task AddAsync(
        Delivery delivery);
    
    Task<IReadOnlyList<Delivery>> GetAvailableDeliveriesAsync();

    Task<IReadOnlyList<Delivery>> GetByDeliveryBoyIdAsync(
        long deliveryBoyId);

    Task<bool> TryAssignDeliveryBoyAsync(
        long deliveryId,
        long deliveryBoyId,
        DateTimeOffset acceptedAt);
    
    Task AddStatusHistoryAsync(
        DeliveryStatusHistory history);

    Task<bool> TryMarkPickedUpAsync(
        long deliveryId,
        long deliveryBoyId,
        DateTimeOffset pickedUpAt);

    Task<bool> TryMarkInTransitAsync(
        long deliveryId,
        long deliveryBoyId,
        DateTimeOffset inTransitAt);

    Task<bool> TryMarkFailedAsync(
        long deliveryId,
        long deliveryBoyId,
        string reason,
        DateTimeOffset failedAt);

    Task<bool> TryCompleteDeliveryAsync(
        long deliveryId,
        long collectorId,
        DateTimeOffset deliveredAt);

    Task<IReadOnlyList<Delivery>> GetAllAsync();
}
