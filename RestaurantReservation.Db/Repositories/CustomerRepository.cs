using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;
using Microsoft.EntityFrameworkCore;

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

    public async Task<List<Customer>>
        GetCustomersByMinimumPartySizeAsync(
            int partySize,
            CancellationToken cancellationToken = default)
    {
        if (partySize < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(partySize),
                "Party size cannot be negative.");
        }

        return await Context.Customers
            .FromSqlInterpolated(
                $"""
                 EXEC [dbo].[GetCustomersByMinimumPartySize]
                     @PartySize = {partySize}
                 """)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}