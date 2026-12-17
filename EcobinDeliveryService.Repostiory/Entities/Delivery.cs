using System;
using EcobinDeliveryService.Shared.Enums;

namespace EcobinDeliveryService.Repostiory.Entities;

public class Delivery
{
    public long Id { get; set; }

    // External ID from Product Service
    public Guid ProductId { get; set; }

    // External IDs from Identity Service
    public long SellerId { get; set; }

    public long CollectorId { get; set; }

    // External ID from Identity Service
    // Null until a Delivery Boy accepts the delivery
    public long? DeliveryBoyId { get; set; }

    public DeliveryStatus Status { get; set; } = DeliveryStatus.Requested;

    // The schedule selected by the Collector
    public long? SelectedScheduleId { get; set; }

    public DeliveryScheduleOption? SelectedSchedule { get; set; }

    // Seller's address
    public string PickupAddress { get; set; } = string.Empty;

    // Collector's address
    public string? DestinationAddress { get; set; } = string.Empty;

    public string? Notes { get; set; }

    // Delivery Boy assignment timestamp
    public DateTimeOffset? DeliveryBoyAcceptedAt { get; set; }

    // Waste collected from Seller
    public DateTimeOffset? PickedUpAt { get; set; }

    // Transportation started
    public DateTimeOffset? InTransitAt { get; set; }

    // Collector confirmed receipt
    public DateTimeOffset? DeliveredAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public ICollection<DeliveryScheduleOption> ScheduleOptions { get; set; }
        = new List<DeliveryScheduleOption>();

    public ICollection<DeliveryStatusHistory> StatusHistories { get; set; }
        = new List<DeliveryStatusHistory>();
}
