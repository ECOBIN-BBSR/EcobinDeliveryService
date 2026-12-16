using System;

namespace EcobinDeliveryService.Service.Abstractions;

public interface IFailDeliveryByDeliveryBoyService
{
    Task<bool> HandleAsync(
        long deliveryId,
        long deliveryBoyId,
        string reason);
}
