using System;

namespace EcobinDeliveryService.Shared.DTOs.Request;

public class FailDeliveryByDeliveryBoyRequestDto
{
    public string Reason { get; set; } = string.Empty;
}
