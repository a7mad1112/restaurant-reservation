using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class MenuItemRepository
    : CrudRepository<MenuItem>
{
    public MenuItemRepository(
        RestaurantReservationDbContext context)
        : base(context)
    {
    }

    protected override int GetPrimaryKey(MenuItem entity)
    {
        return entity.ItemId;
    }
}