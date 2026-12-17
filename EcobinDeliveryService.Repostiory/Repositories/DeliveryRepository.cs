using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Entities;
using EcobinDeliveryService.Repostiory.Persistence;
using EcobinDeliveryService.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace EcobinDeliveryService.Repostiory.Repositories;

public class DeliveryRepository : IDeliveryRepository
{
    private readonly ApplicationDbContext _context;

    public DeliveryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Delivery?> GetByIdAsync(long id)
    {
        return await _context.Deliveries
            .Include(d => d.ScheduleOptions)
            .Include(d => d.StatusHistories)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<IReadOnlyList<Delivery>> GetBySellerIdAsync(long sellerId)
    {
        return await _context.Deliveries
            .AsNoTracking()
            .Where(d => d.SellerId == sellerId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Delivery>> GetByCollectorIdAsync(long collectorId)
    {
        return await _context.Deliveries
            .AsNoTracking()
            .Where(d => d.CollectorId == collectorId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Delivery delivery)
    {
        await _context.Deliveries.AddAsync(delivery);
    }

    public async Task<IReadOnlyList<Delivery>> GetAvailableDeliveriesAsync()
    {
        return await _context.Deliveries
            .AsNoTracking()
            .Include(d => d.SelectedSchedule)
            .Where(d =>
                d.Status == DeliveryStatus.Accepted &&
                d.SelectedScheduleId != null &&
                d.DeliveryBoyId == null)
            .OrderBy(d => d.CreatedAt)
            .ToListAsync();
    }

public async Task<IReadOnlyList<Delivery>> GetByDeliveryBoyIdAsync(
    long deliveryBoyId)
{
    return await _context.Deliveries
        .AsNoTracking()
        .Include(d => d.SelectedSchedule)
        .Where(d => d.DeliveryBoyId == deliveryBoyId)
        .OrderByDescending(d => d.UpdatedAt)
        .ToListAsync();
}

    public async Task<bool> TryAssignDeliveryBoyAsync(
        long deliveryId,
        long deliveryBoyId,
        DateTimeOffset acceptedAt)
    {
        var affectedRows = await _context.Deliveries
            .Where(d =>
                d.Id == deliveryId &&
                d.Status == DeliveryStatus.Accepted &&
                d.SelectedScheduleId != null &&
                d.DeliveryBoyId == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.DeliveryBoyId, deliveryBoyId)
                .SetProperty(d => d.Status, DeliveryStatus.DeliveryAssigned)
                .SetProperty(d => d.DeliveryBoyAcceptedAt, acceptedAt)
                .SetProperty(d => d.UpdatedAt, acceptedAt));

        return affectedRows == 1;
    }
    
    public async Task AddStatusHistoryAsync(DeliveryStatusHistory history)
    {
        await _context.DeliveryStatusHistories.AddAsync(history);
    }


    public async Task<bool> TryMarkPickedUpAsync(
        long deliveryId,
        long deliveryBoyId,
        DateTimeOffset pickedUpAt)
    {
        var affectedRows = await _context.Deliveries
            .Where(d =>
                d.Id == deliveryId &&
                d.DeliveryBoyId == deliveryBoyId &&
                d.Status == DeliveryStatus.DeliveryAssigned)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.Status, DeliveryStatus.Pickup)
                .SetProperty(d => d.PickedUpAt, pickedUpAt)
                .SetProperty(d => d.UpdatedAt, pickedUpAt));

        return affectedRows == 1;
    }

    public async Task<bool> TryMarkInTransitAsync(
        long deliveryId,
        long deliveryBoyId,
        DateTimeOffset inTransitAt)
    {
        var affectedRows = await _context.Deliveries
            .Where(d =>
                d.Id == deliveryId &&
                d.DeliveryBoyId == deliveryBoyId &&
                d.Status == DeliveryStatus.Pickup)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.Status, DeliveryStatus.InTransit)
                .SetProperty(d => d.InTransitAt, inTransitAt)
                .SetProperty(d => d.UpdatedAt, inTransitAt));

        return affectedRows == 1;
    }


    public async Task<bool> TryMarkFailedAsync(
        long deliveryId,
        long deliveryBoyId,
        string reason,
        DateTimeOffset failedAt)
    {
        var affectedRows = await _context.Deliveries
            .Where(d =>
                d.Id == deliveryId &&
                d.DeliveryBoyId == deliveryBoyId &&
                (d.Status == DeliveryStatus.DeliveryAssigned ||
                d.Status == DeliveryStatus.Pickup ||
                d.Status == DeliveryStatus.InTransit))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.Status, DeliveryStatus.Failed)
                .SetProperty(d => d.UpdatedAt, failedAt));

        return affectedRows == 1;
    }

    public async Task<bool> TryCompleteDeliveryAsync(
        long deliveryId,
        long collectorId,
        DateTimeOffset deliveredAt)
    {
        var affectedRows = await _context.Deliveries
            .Where(d =>
                d.Id == deliveryId &&
                d.CollectorId == collectorId &&
                d.Status == DeliveryStatus.InTransit)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.Status, DeliveryStatus.Delivered)
                .SetProperty(d => d.DeliveredAt, deliveredAt)
                .SetProperty(d => d.UpdatedAt, deliveredAt));

        return affectedRows == 1;
    }

    public async Task<IReadOnlyList<Delivery>> GetAllAsync()
    {
        return await _context.Deliveries
            .AsNoTracking()
            .Include(d => d.ScheduleOptions)
            .Include(d => d.StatusHistories)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }
}