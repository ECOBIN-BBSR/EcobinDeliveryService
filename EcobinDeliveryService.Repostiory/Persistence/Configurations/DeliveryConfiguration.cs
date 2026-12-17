using System;
using EcobinDeliveryService.Repostiory.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcobinDeliveryService.Repostiory.Persistence.Configurations;

public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.ToTable("deliveries");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.ProductId)
            .IsRequired();

        builder.Property(d => d.SellerId)
            .IsRequired();

        builder.Property(d => d.CollectorId)
            .IsRequired();

        // Delivery Boy assignment
        builder.Property(d => d.DeliveryBoyId)
            .IsRequired(false);

        builder.Property(d => d.DeliveryBoyAcceptedAt);

        // Delivery status
        builder.Property(d => d.Status)
            .HasConversion<int>()
            .IsRequired();

        // Addresses
        builder.Property(d => d.PickupAddress)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(d => d.DestinationAddress)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(d => d.Notes)
            .HasMaxLength(1000);

        // Transportation timestamps
        builder.Property(d => d.PickedUpAt);

        builder.Property(d => d.InTransitAt);

        builder.Property(d => d.DeliveredAt);

        // Audit timestamps
        builder.Property(d => d.CreatedAt)
            .IsRequired();

        builder.Property(d => d.UpdatedAt)
            .IsRequired();

        // Indexes
        builder.HasIndex(d => d.SellerId);

        builder.HasIndex(d => d.CollectorId);

        builder.HasIndex(d => d.DeliveryBoyId);

        builder.HasIndex(d => d.ProductId);

        // Selected schedule relationship
        builder.HasOne(d => d.SelectedSchedule)
            .WithMany()
            .HasForeignKey(d => d.SelectedScheduleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Schedule options relationship
        builder.HasMany(d => d.ScheduleOptions)
            .WithOne(s => s.Delivery)
            .HasForeignKey(s => s.DeliveryId)
            .OnDelete(DeleteBehavior.Cascade);

        // Status history relationship
        builder.HasMany(d => d.StatusHistories)
            .WithOne(h => h.Delivery)
            .HasForeignKey(h => h.DeliveryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
