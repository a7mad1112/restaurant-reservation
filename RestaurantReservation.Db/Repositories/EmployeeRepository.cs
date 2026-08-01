using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Views;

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

    public async Task<List<Employee>> ListManagersAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.Employees
            .AsNoTracking()
            .Include(employee => employee.Restaurant)
            .Where(employee => employee.Position == "Manager")
            .OrderBy(employee => employee.FirstName)
            .ThenBy(employee => employee.LastName)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal?> CalculateAverageOrderAmountAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        if (employeeId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(employeeId),
                "Employee ID must be greater than zero.");
        }

        return await Context.Orders
            .AsNoTracking()
            .Where(order => order.EmployeeId == employeeId)
            .Select(order => (decimal?)order.TotalAmount)
            .AverageAsync(cancellationToken);
    }

    public async Task<List<EmployeeRestaurantDetailsView>>
        ListEmployeeRestaurantDetailsAsync(
            CancellationToken cancellationToken = default)
    {
        return await Context.EmployeeRestaurantDetails
            .AsNoTracking()
            .OrderBy(view => view.RestaurantName)
            .ThenBy(view => view.EmployeeName)
            .ToListAsync(cancellationToken);
    }
}