using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class RestaurantRepository
    : CrudRepository<Restaurant>
{
    public RestaurantRepository(
        RestaurantReservationDbContext context)
        : base(context)
    {
    }

    protected override int GetPrimaryKey(Restaurant entity)
    {
        return entity.RestaurantId;
    }
}