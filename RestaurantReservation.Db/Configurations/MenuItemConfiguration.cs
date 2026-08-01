using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Configurations;

public sealed class MenuItemConfiguration
    : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.ToTable(
            "MenuItems",
            tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_MenuItems_Price_NonNegative",
                    "[Price] >= 0");
            });

        builder.HasKey(menuItem => menuItem.ItemId);

        builder.Property(menuItem => menuItem.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(menuItem => menuItem.Description)
            .HasMaxLength(1000);

        builder.Property(menuItem => menuItem.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.HasOne(menuItem => menuItem.Restaurant)
            .WithMany(restaurant => restaurant.MenuItems)
            .HasForeignKey(menuItem => menuItem.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}