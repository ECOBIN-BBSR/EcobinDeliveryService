using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinDeliveryService.Service.Services;

public class AcceptDeliveryService : IAcceptDeliveryService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly IUserServiceClient _userServiceClient;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AcceptDeliveryService> _logger;

    public AcceptDeliveryService(
        IDeliveryRepository deliveryRepository,
        IUserServiceClient userServiceClient,
        IUnitOfWork unitOfWork,
        ILogger<AcceptDeliveryService> logger)
    {
        _deliveryRepository = deliveryRepository;
        _userServiceClient = userServiceClient;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(
        long deliveryId,
        long collectorId,
        long scheduleOptionId,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        var delivery = await _deliveryRepository.GetByIdAsync(deliveryId);

        if (delivery == null)
            return false;

        // Only the assigned collector can accept the delivery.
        if (delivery.CollectorId != collectorId)
        {
            _logger.LogWarning(
                "Collector {CollectorId} attempted to accept delivery {DeliveryId} assigned to another collector.",
                collectorId,
                deliveryId);

            return false;
        }

        // A delivery can only be accepted while it is Requested.
        if (delivery.Status != DeliveryStatus.Requested)
        {
            throw new InvalidOperationException(
                "This delivery cannot be accepted in its current status.");
        }

        // The selected schedule must belong to this delivery.
        var selectedSchedule = delivery.ScheduleOptions
            .FirstOrDefault(s => s.Id == scheduleOptionId);

        if (selectedSchedule == null)
            return false;

        // Retrieve Collector details from SellerService.
        var collector = await _userServiceClient.GetCollectorDeliveryDetailsAsync(
            collectorId,
            accessToken,
            cancellationToken);

        if (collector == null || string.IsNullOrWhiteSpace(collector.Address))
        {
            throw new InvalidOperationException(
                "Collector details or destination address could not be retrieved.");
        }

        var now = DateTimeOffset.UtcNow;

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            delivery.SelectedScheduleId = selectedSchedule.Id;
            delivery.DestinationAddress = collector.Address;
            delivery.Status = DeliveryStatus.Accepted;
            delivery.UpdatedAt = now;

            delivery.StatusHistories.Add(new DeliveryStatusHistory
            {
                DeliveryId = delivery.Id,
                PreviousStatus = DeliveryStatus.Requested,
                NewStatus = DeliveryStatus.Accepted,
                ChangedByUserId = collectorId,
                ChangedAt = now,
                Remarks = "Collector accepted the proposed schedule."
            });

            await _unitOfWork.SaveChangesAsync();
        });

        _logger.LogInformation(
            "Delivery {DeliveryId} successfully accepted by collector {CollectorId}.",
            deliveryId,
            collectorId);

        return true;
    }
}
