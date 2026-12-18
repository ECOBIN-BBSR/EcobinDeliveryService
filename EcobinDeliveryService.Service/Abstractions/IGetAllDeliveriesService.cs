using System;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Shared.DTOs.Response;

namespace EcobinDeliveryService.Service.Abstractions;

public interface IGetAllDeliveriesService
{
    Task<IReadOnlyList<DeliveryDetailsResponseDto>> HandleAsync();
}
