using System;
using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinDeliveryService.Service.Services;

public class AcceptDeliveryBoyService : IAcceptDeliveryBoyService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AcceptDeliveryBoyService> _logger;

    public AcceptDeliveryBoyService(
        IDeliveryRepository deliveryRepository,
        IUnitOfWork unitOfWork,
        ILogger<AcceptDeliveryBoyService> logger)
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
        var assigned = false;

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            assigned = await _deliveryRepository.TryAssignDeliveryBoyAsync(
                deliveryId,
                deliveryBoyId,
                now);

            if (!assigned)
                return;

            await _deliveryRepository.AddStatusHistoryAsync(
                new DeliveryStatusHistory
                {
                    DeliveryId = deliveryId,
                    PreviousStatus = DeliveryStatus.Accepted,
                    NewStatus = DeliveryStatus.DeliveryAssigned,
                    ChangedByUserId = deliveryBoyId,
                    ChangedAt = now,
                    Remarks = "Delivery accepted by Delivery Boy."
                });

            await _unitOfWork.SaveChangesAsync();
        });

        if (!assigned)
        {
            _logger.LogWarning(
                "Delivery Boy {DeliveryBoyId} could not claim delivery {DeliveryId}. It may already be assigned or unavailable.",
                deliveryBoyId,
                deliveryId);

            return false;
        }

        _logger.LogInformation(
            "Delivery {DeliveryId} successfully assigned to Delivery Boy {DeliveryBoyId}.",
            deliveryId,
            deliveryBoyId);

        return true;
    }
}
