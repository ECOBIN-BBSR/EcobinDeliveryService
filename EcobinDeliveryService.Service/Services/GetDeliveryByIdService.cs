
using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.DTOs.Response;
using Microsoft.Extensions.Logging;

namespace EcobinDeliveryService.Service.Services;

public class GetDeliveryByIdService : IGetDeliveryByIdService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly ILogger<GetDeliveryByIdService> _logger;

    public GetDeliveryByIdService(
        IDeliveryRepository deliveryRepository,
        ILogger<GetDeliveryByIdService> logger)
    {
        _deliveryRepository = deliveryRepository;
        _logger = logger;
    }

    public async Task<DeliveryDetailsResponseDto?> HandleAsync(
        long deliveryId,
        long userId,
        string role)
    {
        var delivery = await _deliveryRepository.GetByIdAsync(deliveryId);

        if (delivery == null)
            return null;

        bool isAuthorized =
            (role == "Seller" && delivery.SellerId == userId) ||
            (role == "Collector" && delivery.CollectorId == userId) ||
            (role == "DeliveryBoy" && delivery.DeliveryBoyId == userId);

        if (!isAuthorized)
        {
            _logger.LogWarning(
                "User {UserId} with role {Role} attempted to access delivery {DeliveryId} without authorization.",
                userId,
                role,
                deliveryId);

            return null;
        }

        return new DeliveryDetailsResponseDto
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
            UpdatedAt = delivery.UpdatedAt,

            ScheduleOptions = delivery.ScheduleOptions
                .OrderBy(s => s.StartAt)
                .Select(s => new DeliveryScheduleResponseDto
                {
                    Id = s.Id,
                    StartAt = s.StartAt,
                    EndAt = s.EndAt,
                    CreatedByUserId = s.CreatedByUserId,
                    CreatedAt = s.CreatedAt
                })
                .ToList(),

            StatusHistories = delivery.StatusHistories
                .OrderBy(h => h.ChangedAt)
                .Select(h => new DeliveryStatusHistoryResponseDto
                {
                    PreviousStatus = h.PreviousStatus,
                    NewStatus = h.NewStatus,
                    ChangedByUserId = h.ChangedByUserId,
                    ChangedAt = h.ChangedAt,
                    Remarks = h.Remarks
                })
                .ToList()
        };
    }
}
