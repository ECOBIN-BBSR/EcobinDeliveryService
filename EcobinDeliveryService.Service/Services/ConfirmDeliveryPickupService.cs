using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinDeliveryService.Service.Services;

public class ConfirmDeliveryPickupService : IConfirmDeliveryPickupService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ConfirmDeliveryPickupService> _logger;

    public ConfirmDeliveryPickupService(
        IDeliveryRepository deliveryRepository,
        IUnitOfWork unitOfWork,
        ILogger<ConfirmDeliveryPickupService> logger)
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
            updated = await _deliveryRepository.TryMarkPickedUpAsync(
                deliveryId,
                deliveryBoyId,
                now);

            if (!updated)
                return;

            await _deliveryRepository.AddStatusHistoryAsync(
                new DeliveryStatusHistory
                {
                    DeliveryId = deliveryId,
                    PreviousStatus = DeliveryStatus.DeliveryAssigned,
                    NewStatus = DeliveryStatus.Pickup,
                    ChangedByUserId = deliveryBoyId,
                    ChangedAt = now,
                    Remarks = "Delivery Boy confirmed waste collection from Seller."
                });

            await _unitOfWork.SaveChangesAsync();
        });

        if (updated)
        {
            _logger.LogInformation(
                "Delivery {DeliveryId} picked up by Delivery Boy {DeliveryBoyId}.",
                deliveryId,
                deliveryBoyId);
        }

        return updated;
    }
}
