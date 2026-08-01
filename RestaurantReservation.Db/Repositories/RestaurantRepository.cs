using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;
using Microsoft.EntityFrameworkCore;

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

    public async Task<decimal> CalculateTotalRevenueAsync(
        int restaurantId,
        CancellationToken cancellationToken = default)
    {
        if (restaurantId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(restaurantId),
                "Restaurant ID must be greater than zero.");
        }

        decimal? revenue = await Context.Restaurants
            .AsNoTracking()
            .Where(restaurant =>
                restaurant.RestaurantId == restaurantId)
            .Select(restaurant =>
                (decimal?)Context.CalculateRestaurantRevenue(
                    restaurant.RestaurantId))
            .SingleOrDefaultAsync(cancellationToken);

        if (revenue is null)
        {
            throw new KeyNotFoundException(
                $"Restaurant with ID {restaurantId} was not found.");
        }

        return revenue.Value;
    }
}