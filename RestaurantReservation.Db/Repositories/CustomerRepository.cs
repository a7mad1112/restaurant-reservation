using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class CustomerRepository
    : CrudRepository<Customer>
{
    public CustomerRepository(
        RestaurantReservationDbContext context)
        : base(context)
    {
    }

    protected override int GetPrimaryKey(Customer entity)
    {
        return entity.CustomerId;
    }
}