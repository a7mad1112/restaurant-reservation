using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Views;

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

    public async Task<List<Reservation>>
        GetReservationsByCustomerAsync(
            int customerId,
            CancellationToken cancellationToken = default)
    {
        if (customerId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(customerId),
                "Customer ID must be greater than zero.");
        }

        return await Context.Reservations
            .AsNoTracking()
            .Include(reservation => reservation.Customer)
            .Include(reservation => reservation.Restaurant)
            .Include(reservation => reservation.Table)
            .Where(reservation =>
                reservation.CustomerId == customerId)
            .OrderByDescending(reservation =>
                reservation.ReservationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ReservationDetailsView>>
        ListReservationDetailsAsync(
            CancellationToken cancellationToken = default)
    {
        return await Context.ReservationDetails
            .AsNoTracking()
            .OrderByDescending(view =>
                view.ReservationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Reservation>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.Reservations
            .AsNoTracking()
            .OrderBy(reservation => reservation.ReservationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Reservation?> GetByIdAsync(
        int reservationId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Reservations
            .AsNoTracking()
            .SingleOrDefaultAsync(
                reservation => reservation.ReservationId == reservationId,
                cancellationToken);
    }
}