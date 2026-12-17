using System.Text.Json.Serialization;

namespace EcobinDeliveryService.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DeliveryStatus
{
    Requested = 1,
    Accepted = 2,
    Pickup = 3,
    DeliveryAssigned = 4,
    InTransit = 5,
    Delivered = 6,
    Cancelled = 7,
    Failed = 8,
}
