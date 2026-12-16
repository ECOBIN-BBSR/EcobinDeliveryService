using System;
using EcobinDeliveryService.Shared.DTOs.Response;

namespace EcobinDeliveryService.Service.Abstractions;

public interface IGetAvailableDeliveriesService
{
    Task<IReadOnlyList<AvailableDeliveryResponseDto>> HandleAsync();
}
