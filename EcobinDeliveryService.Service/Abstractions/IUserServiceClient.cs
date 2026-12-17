using System;
using EcobinDeliveryService.Shared.DTOs.Response;

namespace EcobinDeliveryService.Service.Abstractions;

public interface IUserServiceClient
{
    Task<CollectorDeliveryDetailsResponseDto?> GetCollectorDeliveryDetailsAsync(
        long collectorId,
        string accessToken,
        CancellationToken cancellationToken = default);
}
