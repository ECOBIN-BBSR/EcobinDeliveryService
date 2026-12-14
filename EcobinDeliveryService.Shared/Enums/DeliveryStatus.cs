using System.Text.Json.Serialization;

namespace EcobinDeliveryService.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DeliveryStatus
{
    Requested = 1,
    Accepted = 2,
    Pickup = 3,
    Delivered = 4,
    Cancelled = 5,
    Failed = 6
}
