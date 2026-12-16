using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinDeliveryService.Service.Services;

public class ConfirmDeliveryReceiptService : IConfirmDeliveryReceiptService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ConfirmDeliveryReceiptService> _logger;

    public ConfirmDeliveryReceiptService(
        IDeliveryRepository deliveryRepository,
        IUnitOfWork unitOfWork,
        ILogger<ConfirmDeliveryReceiptService> logger)
    {
        _deliveryRepository = deliveryRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(
        long deliveryId,
        long collectorId)
    {
        var now = DateTimeOffset.UtcNow;
        var completed = false;

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var delivery = await _deliveryRepository.GetByIdAsync(deliveryId);

            if (delivery == null ||
                delivery.CollectorId != collectorId ||
                delivery.Status != DeliveryStatus.InTransit)
                return;

            completed = await _deliveryRepository.TryCompleteDeliveryAsync(
                deliveryId,
                collectorId,
                now);

            if (!completed)
                return;

            await _deliveryRepository.AddStatusHistoryAsync(
                new DeliveryStatusHistory
                {
                    DeliveryId = deliveryId,
                    PreviousStatus = DeliveryStatus.InTransit,
                    NewStatus = DeliveryStatus.Delivered,
                    ChangedByUserId = collectorId,
                    ChangedAt = now,
                    Remarks = "Collector confirmed receipt of the waste."
                });

            await _unitOfWork.SaveChangesAsync();
        });

        if (completed)
        {
            _logger.LogInformation(
                "Delivery {DeliveryId} receipt confirmed by Collector {CollectorId}.",
                deliveryId,
                collectorId);
        }

        return completed;
    }
}
