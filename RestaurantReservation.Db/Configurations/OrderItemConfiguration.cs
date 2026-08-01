using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Configurations;

public sealed class OrderItemConfiguration
    : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable(
            "OrderItems",
            tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_OrderItems_Quantity_Positive",
                    "[Quantity] > 0");
            });

        builder.HasKey(orderItem => orderItem.OrderItemId);

        builder.Property(orderItem => orderItem.Quantity)
            .IsRequired();

        builder.HasIndex(orderItem => new
            {
                orderItem.OrderId,
                orderItem.ItemId
            })
            .IsUnique()
            .HasDatabaseName("UX_OrderItems_OrderId_ItemId");

        builder.HasOne(orderItem => orderItem.Order)
            .WithMany(order => order.OrderItems)
            .HasForeignKey(orderItem => orderItem.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(orderItem => orderItem.MenuItem)
            .WithMany(menuItem => menuItem.OrderItems)
            .HasForeignKey(orderItem => orderItem.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}