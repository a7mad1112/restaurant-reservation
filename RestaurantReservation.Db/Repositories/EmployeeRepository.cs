using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class EmployeeRepository
    : CrudRepository<Employee>
{
    public EmployeeRepository(
        RestaurantReservationDbContext context)
        : base(context)
    {
    }

    protected override int GetPrimaryKey(Employee entity)
    {
        return entity.EmployeeId;
    }
}