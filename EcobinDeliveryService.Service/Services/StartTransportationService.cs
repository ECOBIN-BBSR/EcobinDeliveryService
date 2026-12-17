using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinDeliveryService.Service.Services;

public class StartTransportationService : IStartTransportationService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<StartTransportationService> _logger;

    public StartTransportationService(
        IDeliveryRepository deliveryRepository,
        IUnitOfWork unitOfWork,
        ILogger<StartTransportationService> logger)
    {
        _deliveryRepository = deliveryRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(
        long deliveryId,
        long deliveryBoyId)
    {
        var now = DateTimeOffset.UtcNow;
        var updated = false;

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            updated = await _deliveryRepository.TryMarkInTransitAsync(
                deliveryId,
                deliveryBoyId,
                now);

            if (!updated)
                return;

            await _deliveryRepository.AddStatusHistoryAsync(
                new DeliveryStatusHistory
                {
                    DeliveryId = deliveryId,
                    PreviousStatus = DeliveryStatus.Pickup,
                    NewStatus = DeliveryStatus.InTransit,
                    ChangedByUserId = deliveryBoyId,
                    ChangedAt = now,
                    Remarks = "Delivery Boy started transportation to Collector."
                });

            await _unitOfWork.SaveChangesAsync();
        });

        if (updated)
        {
            _logger.LogInformation(
                "Delivery {DeliveryId} is now in transit with Delivery Boy {DeliveryBoyId}.",
                deliveryId,
                deliveryBoyId);
        }

        return updated;
    }
}
