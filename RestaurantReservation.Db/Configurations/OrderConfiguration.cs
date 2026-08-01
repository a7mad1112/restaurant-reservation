using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Configurations;

public sealed class OrderConfiguration
    : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable(
            "Orders",
            tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_Orders_TotalAmount_NonNegative",
                    "[TotalAmount] >= 0");
            });

        builder.HasKey(order => order.OrderId);

        builder.Property(order => order.OrderDate)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(order => order.TotalAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.HasOne(order => order.Reservation)
            .WithMany(reservation => reservation.Orders)
            .HasForeignKey(order => order.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.Employee)
            .WithMany(employee => employee.Orders)
            .HasForeignKey(order => order.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}