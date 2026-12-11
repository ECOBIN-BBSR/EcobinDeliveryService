
using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinDeliveryService.Service.Services;

public class CancelDeliveryService : ICancelDeliveryService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CancelDeliveryService> _logger;

    public CancelDeliveryService(
        IDeliveryRepository deliveryRepository,
        IUnitOfWork unitOfWork,
        ILogger<CancelDeliveryService> logger)
    {
        _deliveryRepository = deliveryRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(
        long deliveryId,
        long userId,
        string role,
        string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Cancellation reason is required.");

        var delivery = await _deliveryRepository.GetByIdAsync(deliveryId);

        if (delivery == null)
            return false;

        // Verify that the user owns or is assigned to this delivery.
        bool isAuthorized =
            (role == "Seller" && delivery.SellerId == userId) ||
            (role == "Collector" && delivery.CollectorId == userId);

        if (!isAuthorized)
        {
            _logger.LogWarning(
                "User {UserId} with role {Role} attempted to cancel delivery {DeliveryId} without authorization.",
                userId,
                role,
                deliveryId);

            return false;
        }

        // Only Requested and Accepted deliveries can be cancelled.
        if (delivery.Status != DeliveryStatus.Requested &&
            delivery.Status != DeliveryStatus.Accepted)
        {
            throw new InvalidOperationException(
                "This delivery cannot be cancelled in its current status.");
        }

        var previousStatus = delivery.Status;
        var now = DateTimeOffset.UtcNow;

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            delivery.Status = DeliveryStatus.Cancelled;
            delivery.UpdatedAt = now;

            delivery.StatusHistories.Add(new DeliveryStatusHistory
            {
                DeliveryId = delivery.Id,
                PreviousStatus = previousStatus,
                NewStatus = DeliveryStatus.Cancelled,
                ChangedByUserId = userId,
                ChangedAt = now,
                Remarks = $"Cancelled by {role}. Reason: {reason.Trim()}"
            });

            await _unitOfWork.SaveChangesAsync();
        });

        _logger.LogInformation(
            "Delivery {DeliveryId} cancelled by {Role} {UserId}. Previous status: {PreviousStatus}.",
            deliveryId,
            role,
            userId,
            previousStatus);

        return true;
    }
}
