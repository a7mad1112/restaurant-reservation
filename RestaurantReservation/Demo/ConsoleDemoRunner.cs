using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Repositories;
using DbOrder = RestaurantReservation.Db.Models.Order;
using DbTable = RestaurantReservation.Db.Models.Table;

namespace RestaurantReservation.Demo;

public sealed class ConsoleDemoRunner
{
    private readonly CustomerRepository _customers;
    private readonly RestaurantRepository _restaurants;
    private readonly TableRepository _tables;
    private readonly ReservationRepository _reservations;
    private readonly EmployeeRepository _employees;
    private readonly MenuItemRepository _menuItems;
    private readonly OrderRepository _orders;
    private readonly OrderItemRepository _orderItems;

    public ConsoleDemoRunner(
        CustomerRepository customers,
        RestaurantRepository restaurants,
        TableRepository tables,
        ReservationRepository reservations,
        EmployeeRepository employees,
        MenuItemRepository menuItems,
        OrderRepository orders,
        OrderItemRepository orderItems)
    {
        _customers = customers;
        _restaurants = restaurants;
        _tables = tables;
        _reservations = reservations;
        _employees = employees;
        _menuItems = menuItems;
        _orders = orders;
        _orderItems = orderItems;
    }

    public async Task RunAsync(
        CancellationToken cancellationToken = default)
    {
        Restaurant? restaurant = null;
        Customer? customer = null;
        DbTable? table = null;
        Employee? employee = null;
        MenuItem? menuItem = null;
        Reservation? reservation = null;
        DbOrder? order = null;
        OrderItem? orderItem = null;

        try
        {
            string suffix = Guid.NewGuid().ToString("N")[..8];
            DateTime reservationDate = DateTime.UtcNow.AddDays(7);

            PrintSection("CREATE");

            restaurant = await _restaurants.CreateAsync(
                new Restaurant
                {
                    Name = $"Demo Restaurant {suffix}",
                    Address = "Demo Address",
                    PhoneNumber = "0599000000",
                    OpeningHours = "09:00 - 23:00"
                },
                cancellationToken);

            customer = await _customers.CreateAsync(
                new Customer
                {
                    FirstName = "Demo",
                    LastName = "Customer",
                    Email = $"demo.{suffix}@example.com",
                    PhoneNumber = "0599111111"
                },
                cancellationToken);

            table = await _tables.CreateAsync(
                new DbTable
                {
                    RestaurantId = restaurant.RestaurantId,
                    Capacity = 4
                },
                cancellationToken);

            employee = await _employees.CreateAsync(
                new Employee
                {
                    RestaurantId = restaurant.RestaurantId,
                    FirstName = "Demo",
                    LastName = "Manager",
                    Position = "Manager"
                },
                cancellationToken);

            menuItem = await _menuItems.CreateAsync(
                new MenuItem
                {
                    RestaurantId = restaurant.RestaurantId,
                    Name = "Demo Burger",
                    Description = "Temporary menu item",
                    Price = 10m
                },
                cancellationToken);

            reservation = await _reservations.CreateAsync(
                new Reservation
                {
                    CustomerId = customer.CustomerId,
                    RestaurantId = restaurant.RestaurantId,
                    TableId = table.TableId,
                    ReservationDate = reservationDate,
                    PartySize = 2
                },
                cancellationToken);

            order = await _orders.CreateAsync(
                new DbOrder
                {
                    ReservationId = reservation.ReservationId,
                    EmployeeId = employee.EmployeeId,
                    OrderDate = reservationDate.AddMinutes(15),
                    TotalAmount = 20m
                },
                cancellationToken);

            orderItem = await _orderItems.CreateAsync(
                new OrderItem
                {
                    OrderId = order.OrderId,
                    ItemId = menuItem.ItemId,
                    Quantity = 2
                },
                cancellationToken);

            Console.WriteLine("All entities were created.");

            PrintSection("UPDATE");

            restaurant.Address = "Updated Address";
            customer.PhoneNumber = "0599222222";
            table.Capacity = 6;
            employee.LastName = "Updated Manager";
            menuItem.Price = 12m;
            reservation.PartySize = 3;
            orderItem.Quantity = 3;
            order.TotalAmount = menuItem.Price * orderItem.Quantity;

            await _restaurants.UpdateAsync(restaurant, cancellationToken);
            await _customers.UpdateAsync(customer, cancellationToken);
            await _tables.UpdateAsync(table, cancellationToken);
            await _employees.UpdateAsync(employee, cancellationToken);
            await _menuItems.UpdateAsync(menuItem, cancellationToken);
            await _reservations.UpdateAsync(reservation, cancellationToken);
            await _orderItems.UpdateAsync(orderItem, cancellationToken);
            await _orders.UpdateAsync(order, cancellationToken);

            Console.WriteLine("All entities were updated.");

            PrintSection("QUERY METHODS");

            var managers =
                await _employees.ListManagersAsync(cancellationToken);

            var customerReservations =
                await _reservations.GetReservationsByCustomerAsync(
                    customer.CustomerId,
                    cancellationToken);

            var ordersWithItems =
                await _orders.ListOrdersAndMenuItemsAsync(
                    reservation.ReservationId,
                    cancellationToken);

            var orderedItems =
                await _orders.ListOrderedMenuItemsAsync(
                    reservation.ReservationId,
                    cancellationToken);

            decimal? averageOrder =
                await _employees.CalculateAverageOrderAmountAsync(
                    employee.EmployeeId,
                    cancellationToken);

            Console.WriteLine($"Managers: {managers.Count}");
            Console.WriteLine(
                $"Customer reservations: {customerReservations.Count}");
            Console.WriteLine(
                $"Orders with menu items: {ordersWithItems.Count}");
            Console.WriteLine(
                $"Ordered menu items: {orderedItems.Count}");
            Console.WriteLine(
                $"Employee average order: {averageOrder ?? 0:C}");

            PrintSection("DATABASE VIEWS");

            var reservationDetails =
                await _reservations.ListReservationDetailsAsync(
                    cancellationToken);

            var employeeDetails =
                await _employees.ListEmployeeRestaurantDetailsAsync(
                    cancellationToken);

            Console.WriteLine(
                $"Reservation view records: {reservationDetails.Count}");

            Console.WriteLine(
                $"Employee view records: {employeeDetails.Count}");

            PrintSection("DATABASE FUNCTION");

            decimal revenue =
                await _restaurants.CalculateTotalRevenueAsync(
                    restaurant.RestaurantId,
                    cancellationToken);

            Console.WriteLine($"Restaurant revenue: {revenue:C}");

            PrintSection("STORED PROCEDURE");

            var matchingCustomers =
                await _customers.GetCustomersByMinimumPartySizeAsync(
                    2,
                    cancellationToken);

            Console.WriteLine(
                $"Customers with party size greater than 2: " +
                $"{matchingCustomers.Count}");
        }
        finally
        {
            PrintSection("DELETE");

            if (orderItem is not null)
                await _orderItems.DeleteAsync(
                    orderItem.OrderItemId,
                    CancellationToken.None);

            if (order is not null)
                await _orders.DeleteAsync(
                    order.OrderId,
                    CancellationToken.None);

            if (reservation is not null)
                await _reservations.DeleteAsync(
                    reservation.ReservationId,
                    CancellationToken.None);

            if (menuItem is not null)
                await _menuItems.DeleteAsync(
                    menuItem.ItemId,
                    CancellationToken.None);

            if (employee is not null)
                await _employees.DeleteAsync(
                    employee.EmployeeId,
                    CancellationToken.None);

            if (table is not null)
                await _tables.DeleteAsync(
                    table.TableId,
                    CancellationToken.None);

            if (customer is not null)
                await _customers.DeleteAsync(
                    customer.CustomerId,
                    CancellationToken.None);

            if (restaurant is not null)
                await _restaurants.DeleteAsync(
                    restaurant.RestaurantId,
                    CancellationToken.None);

            Console.WriteLine("Temporary demonstration data was deleted.");
        }
    }

    private static void PrintSection(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"----- {title} -----");
    }
}