using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Configurations;

public sealed class ReservationConfiguration
    : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable(
            "Reservations",
            tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_Reservations_PartySize_Positive",
                    "[PartySize] > 0");
            });

        builder.HasKey(reservation => reservation.ReservationId);

        builder.Property(reservation => reservation.ReservationDate)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(reservation => reservation.PartySize)
            .IsRequired();

        builder.HasIndex(reservation => new
            {
                reservation.TableId,
                reservation.ReservationDate
            })
            .IsUnique()
            .HasDatabaseName(
                "UX_Reservations_TableId_ReservationDate");

        builder.HasOne(reservation => reservation.Customer)
            .WithMany(customer => customer.Reservations)
            .HasForeignKey(reservation => reservation.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(reservation => reservation.Restaurant)
            .WithMany(restaurant => restaurant.Reservations)
            .HasForeignKey(reservation => reservation.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(reservation => reservation.Table)
            .WithMany(table => table.Reservations)
            .HasForeignKey(reservation => new
            {
                reservation.RestaurantId,
                reservation.TableId
            })
            .HasPrincipalKey(table => new
            {
                table.RestaurantId,
                table.TableId
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}