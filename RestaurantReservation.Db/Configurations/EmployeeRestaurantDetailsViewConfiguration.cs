using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantReservation.Db.Views;

namespace RestaurantReservation.Db.Configurations;

public class EmployeeRestaurantDetailsViewConfiguration
    : IEntityTypeConfiguration<EmployeeRestaurantDetailsView>
{
    public void Configure(
        EntityTypeBuilder<EmployeeRestaurantDetailsView> builder)
    {
        builder.HasNoKey();

        builder.ToView(
            "vw_EmployeeRestaurantDetails",
            "dbo");
    }
}