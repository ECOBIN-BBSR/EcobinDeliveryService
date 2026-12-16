using System;

namespace EcobinDeliveryService.Service.Abstractions;

public interface IConfirmDeliveryPickupService
{
    Task<bool> HandleAsync(long deliveryId, long deliveryBoyId);
}
