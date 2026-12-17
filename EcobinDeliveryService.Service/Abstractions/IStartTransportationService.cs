using System;

namespace EcobinDeliveryService.Service.Abstractions;

public interface IStartTransportationService
{
    Task<bool> HandleAsync(long deliveryId, long deliveryBoyId);
}
