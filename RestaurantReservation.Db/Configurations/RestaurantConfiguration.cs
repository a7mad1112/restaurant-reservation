using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Configurations;

public sealed class RestaurantConfiguration
    : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.ToTable("Restaurants");

        builder.HasKey(restaurant => restaurant.RestaurantId);

        builder.Property(restaurant => restaurant.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(restaurant => restaurant.Address)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(restaurant => restaurant.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(restaurant => restaurant.OpeningHours)
            .IsRequired()
            .HasMaxLength(100);
    }
}