
using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinDeliveryService.Service.Services;

public class FailDeliveryByDeliveryBoyService
    : IFailDeliveryByDeliveryBoyService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FailDeliveryByDeliveryBoyService> _logger;

    public FailDeliveryByDeliveryBoyService(
        IDeliveryRepository deliveryRepository,
        IUnitOfWork unitOfWork,
        ILogger<FailDeliveryByDeliveryBoyService> logger)
    {
        _deliveryRepository = deliveryRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(
        long deliveryId,
        long deliveryBoyId,
        string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException(
                "A failure reason is required.",
                nameof(reason));

        var now = DateTimeOffset.UtcNow;
        var failed = false;
        DeliveryStatus? previousStatus = null;

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            // Read the current status before performing the conditional update.
            var delivery = await _deliveryRepository.GetByIdAsync(deliveryId);

            if (delivery == null ||
                delivery.DeliveryBoyId != deliveryBoyId)
                return;

            previousStatus = delivery.Status;

            failed = await _deliveryRepository.TryMarkFailedAsync(
                deliveryId,
                deliveryBoyId,
                reason.Trim(),
                now);

            if (!failed)
                return;

            await _deliveryRepository.AddStatusHistoryAsync(
                new DeliveryStatusHistory
                {
                    DeliveryId = deliveryId,
                    PreviousStatus = previousStatus.Value,
                    NewStatus = DeliveryStatus.Failed,
                    ChangedByUserId = deliveryBoyId,
                    ChangedAt = now,
                    Remarks = reason.Trim()
                });

            await _unitOfWork.SaveChangesAsync();
        });

        if (failed)
        {
            _logger.LogInformation(
                "Delivery {DeliveryId} marked as failed by Delivery Boy {DeliveryBoyId}. Reason: {Reason}",
                deliveryId,
                deliveryBoyId,
                reason);
        }

        return failed;
    }
}
