using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.DTOs.Response;
using Microsoft.Extensions.Logging;

namespace EcobinDeliveryService.Service.Services;

public class GetMyDeliveriesService : IGetMyDeliveriesService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly ILogger<GetMyDeliveriesService> _logger;

    public GetMyDeliveriesService(
        IDeliveryRepository deliveryRepository,
        ILogger<GetMyDeliveriesService> logger)
    {
        _deliveryRepository = deliveryRepository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<DeliverySummaryResponseDto>> HandleAsync(
        long userId,
        string role)
    {
        IEnumerable<Delivery> deliveries;

        if (role == "Seller")
        {
            deliveries =
                await _deliveryRepository.GetBySellerIdAsync(userId);
        }
        else if (role == "Collector")
        {
            deliveries =
                await _deliveryRepository.GetByCollectorIdAsync(userId);
        }
        else if (role == "DeliveryBoy")
        {
            deliveries =
                await _deliveryRepository.GetByDeliveryBoyIdAsync(userId);
        }
        else
        {
            _logger.LogWarning(
                "GetMyDeliveries request rejected due to invalid role for user {UserId}.",
                userId);

            throw new UnauthorizedAccessException("Invalid user role.");
        }

        return deliveries.Select(d => new DeliverySummaryResponseDto
        {
            Id = d.Id,
            ProductId = d.ProductId,
            SellerId = d.SellerId,
            CollectorId = d.CollectorId,
            DeliveryBoyId = d.DeliveryBoyId,
            Status = d.Status,
            PickupAddress = d.PickupAddress,
            DestinationAddress = d.DestinationAddress,
            CreatedAt = d.CreatedAt,
            UpdatedAt = d.UpdatedAt,

            // Confirmed schedule
            SelectedSchedule = d.SelectedSchedule == null
                ? null
                : new SelectedScheduleResponseDto
                {
                    Id = d.SelectedSchedule.Id,
                    StartAt = d.SelectedSchedule.StartAt,
                    EndAt = d.SelectedSchedule.EndAt
                }
        }).ToList();
    }
}