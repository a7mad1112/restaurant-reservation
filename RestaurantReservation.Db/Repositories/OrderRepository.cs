using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.DTOs;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class OrderRepository
    : CrudRepository<Order>
{
    public OrderRepository(
        RestaurantReservationDbContext context)
        : base(context)
    {
    }

    protected override int GetPrimaryKey(Order entity)
    {
        return entity.OrderId;
    }

    public async Task<List<OrderWithMenuItemsDto>>
        ListOrdersAndMenuItemsAsync(
            int reservationId,
            CancellationToken cancellationToken = default)
    {
        if (reservationId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(reservationId),
                "Reservation ID must be greater than zero.");
        }

        return await Context.Orders
            .AsNoTracking()
            .Where(order =>
                order.ReservationId == reservationId)
            .OrderBy(order => order.OrderDate)
            .Select(order => new OrderWithMenuItemsDto
            {
                OrderId = order.OrderId,
                ReservationId = order.ReservationId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                EmployeeId = order.EmployeeId,

                EmployeeName =
                    order.Employee.FirstName
                    + " "
                    + order.Employee.LastName,

                MenuItems = order.OrderItems
                    .OrderBy(orderItem =>
                        orderItem.OrderItemId)
                    .Select(orderItem =>
                        new OrderMenuItemDto
                        {
                            ItemId = orderItem.ItemId,

                            Name =
                                orderItem.MenuItem.Name,

                            UnitPrice =
                                orderItem.MenuItem.Price,

                            Quantity =
                                orderItem.Quantity,

                            LineTotal =
                                orderItem.Quantity
                                * orderItem.MenuItem.Price
                        })
                    .ToList()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<OrderedMenuItemDto>>
        ListOrderedMenuItemsAsync(
            int reservationId,
            CancellationToken cancellationToken = default)
    {
        if (reservationId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(reservationId),
                "Reservation ID must be greater than zero.");
        }

        return await Context.OrderItems
            .AsNoTracking()
            .Where(orderItem =>
                orderItem.Order.ReservationId == reservationId)
            .GroupBy(orderItem => new
            {
                orderItem.ItemId,
                orderItem.MenuItem.Name,
                orderItem.MenuItem.Price
            })
            .Select(group => new OrderedMenuItemDto
            {
                ItemId = group.Key.ItemId,
                Name = group.Key.Name,
                UnitPrice = group.Key.Price,

                TotalQuantity = group.Sum(orderItem => orderItem.Quantity),

                TotalAmount = group.Sum(orderItem =>
                    orderItem.Quantity
                    * orderItem.MenuItem.Price)
            })
            .OrderBy(menuItem => menuItem.Name)
            .ToListAsync(cancellationToken);
    }
}