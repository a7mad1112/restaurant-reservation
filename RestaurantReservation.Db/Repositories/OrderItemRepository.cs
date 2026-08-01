using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class OrderItemRepository
    : CrudRepository<OrderItem>
{
    public OrderItemRepository(
        RestaurantReservationDbContext context)
        : base(context)
    {
    }

    protected override int GetPrimaryKey(OrderItem entity)
    {
        return entity.OrderItemId;
    }
}