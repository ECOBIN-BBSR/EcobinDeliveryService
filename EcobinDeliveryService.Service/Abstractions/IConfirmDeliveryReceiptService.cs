using System;

namespace EcobinDeliveryService.Service.Abstractions;

public interface IConfirmDeliveryReceiptService
{
    Task<bool> HandleAsync(long deliveryId, long collectorId);
}
