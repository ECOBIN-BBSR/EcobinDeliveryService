using System;
using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.DTOs.Response;

namespace EcobinDeliveryService.Service.Services;

public class GetAvailableDeliveriesService : IGetAvailableDeliveriesService
{
    private readonly IDeliveryRepository _deliveryRepository;

    public GetAvailableDeliveriesService(
        IDeliveryRepository deliveryRepository)
    {
        _deliveryRepository = deliveryRepository;
    }

    public async Task<IReadOnlyList<AvailableDeliveryResponseDto>> HandleAsync()
    {
        var deliveries =
            await _deliveryRepository.GetAvailableDeliveriesAsync();

        return deliveries.Select(d => new AvailableDeliveryResponseDto
        {
            Id = d.Id,
            ProductId = d.ProductId,
            SellerId = d.SellerId,
            CollectorId = d.CollectorId,
            Status = d.Status,
            SelectedScheduleId = d.SelectedScheduleId,

            SelectedSchedule = d.SelectedSchedule == null
                ? null
                : new DeliveryScheduleResponseDto
                {
                    Id = d.SelectedSchedule.Id,
                    StartAt = d.SelectedSchedule.StartAt,
                    EndAt = d.SelectedSchedule.EndAt,
                    CreatedByUserId = d.SelectedSchedule.CreatedByUserId,
                    CreatedAt = d.SelectedSchedule.CreatedAt
                },

            PickupAddress = d.PickupAddress,
            DestinationAddress = d.DestinationAddress,
            Notes = d.Notes,
            CreatedAt = d.CreatedAt
        }).ToList();
    }
}
