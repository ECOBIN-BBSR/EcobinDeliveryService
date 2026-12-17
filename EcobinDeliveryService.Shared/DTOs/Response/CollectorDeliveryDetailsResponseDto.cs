using System;

namespace EcobinDeliveryService.Shared.DTOs.Response;

public class CollectorDeliveryDetailsResponseDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}
