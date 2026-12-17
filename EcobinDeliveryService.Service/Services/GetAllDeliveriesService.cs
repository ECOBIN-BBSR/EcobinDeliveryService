using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.DTOs.Response;

namespace EcobinDeliveryService.Service.Services;

public class GetAllDeliveriesService : IGetAllDeliveriesService
{
    private readonly IDeliveryRepository _deliveryRepository;

    public GetAllDeliveriesService(
        IDeliveryRepository deliveryRepository)
    {
        _deliveryRepository = deliveryRepository;
    }

    public async Task<IReadOnlyList<DeliveryDetailsResponseDto>> HandleAsync()
    {
        var deliveries = await _deliveryRepository.GetAllAsync();

        return deliveries.Select(delivery => new DeliveryDetailsResponseDto
        {
            Id = delivery.Id,
            ProductId = delivery.ProductId,
            SellerId = delivery.SellerId,
            CollectorId = delivery.CollectorId,
            DeliveryBoyId = delivery.DeliveryBoyId,
            Status = delivery.Status,
            SelectedScheduleId = delivery.SelectedScheduleId,
            PickupAddress = delivery.PickupAddress,
            DestinationAddress = delivery.DestinationAddress,
            Notes = delivery.Notes,
            DeliveryBoyAcceptedAt = delivery.DeliveryBoyAcceptedAt,
            PickedUpAt = delivery.PickedUpAt,
            InTransitAt = delivery.InTransitAt,
            DeliveredAt = delivery.DeliveredAt,
            CreatedAt = delivery.CreatedAt,
            UpdatedAt = delivery.UpdatedAt
        }).ToList();
    }
}