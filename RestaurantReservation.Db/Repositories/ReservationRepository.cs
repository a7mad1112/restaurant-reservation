using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class ReservationRepository
    : CrudRepository<Reservation>
{
    public ReservationRepository(
        RestaurantReservationDbContext context)
        : base(context)
    {
    }

    protected override int GetPrimaryKey(Reservation entity)
    {
        return entity.ReservationId;
    }
}