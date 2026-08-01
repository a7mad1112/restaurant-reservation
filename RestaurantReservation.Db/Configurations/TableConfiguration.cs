using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Configurations;

public sealed class TableConfiguration
    : IEntityTypeConfiguration<Table>
{
    public void Configure(EntityTypeBuilder<Table> builder)
    {
        builder.ToTable(
            "Tables",
            tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_Tables_Capacity_Positive",
                    "[Capacity] > 0");
            });

        builder.HasKey(table => table.TableId);

        builder.HasAlternateKey(table => new
        {
            table.RestaurantId,
            table.TableId
        });

        builder.Property(table => table.Capacity)
            .IsRequired();

        builder.HasOne(table => table.Restaurant)
            .WithMany(restaurant => restaurant.Tables)
            .HasForeignKey(table => table.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}