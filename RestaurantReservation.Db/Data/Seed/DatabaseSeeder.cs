using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Data.Seed;

internal static class DatabaseSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedRestaurants(modelBuilder);
        SeedCustomers(modelBuilder);
        SeedTables(modelBuilder);
        SeedEmployees(modelBuilder);
        SeedMenuItems(modelBuilder);
        SeedReservations(modelBuilder);
        SeedOrders(modelBuilder);
        SeedOrderItems(modelBuilder);
    }

    private static void SeedRestaurants(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>().HasData(
            new
            {
                RestaurantId = 1,
                Name = "Olive Garden",
                Address = "12 Main Street",
                PhoneNumber = "0599000001",
                OpeningHours = "09:00 - 23:00"
            },
            new
            {
                RestaurantId = 2,
                Name = "Urban Plate",
                Address = "25 City Center",
                PhoneNumber = "0599000002",
                OpeningHours = "10:00 - 00:00"
            },
            new
            {
                RestaurantId = 3,
                Name = "Pasta House",
                Address = "8 Market Road",
                PhoneNumber = "0599000003",
                OpeningHours = "11:00 - 23:30"
            },
            new
            {
                RestaurantId = 4,
                Name = "Green Bowl",
                Address = "44 Garden Avenue",
                PhoneNumber = "0599000004",
                OpeningHours = "08:00 - 22:00"
            },
            new
            {
                RestaurantId = 5,
                Name = "Prime Steakhouse",
                Address = "3 Riverside Walk",
                PhoneNumber = "0599000005",
                OpeningHours = "12:00 - 01:00"
            });
    }

    private static void SeedCustomers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new
            {
                CustomerId = 1,
                FirstName = "Ahmad",
                LastName = "Khalil",
                Email = "ahmad.khalil@example.com",
                PhoneNumber = "0599111111"
            },
            new
            {
                CustomerId = 2,
                FirstName = "Sara",
                LastName = "Nasser",
                Email = "sara.nasser@example.com",
                PhoneNumber = "0599222222"
            },
            new
            {
                CustomerId = 3,
                FirstName = "Omar",
                LastName = "Saleh",
                Email = "omar.saleh@example.com",
                PhoneNumber = "0599333333"
            },
            new
            {
                CustomerId = 4,
                FirstName = "Lina",
                LastName = "Haddad",
                Email = "lina.haddad@example.com",
                PhoneNumber = "0599444444"
            },
            new
            {
                CustomerId = 5,
                FirstName = "Yousef",
                LastName = "Mansour",
                Email = "yousef.mansour@example.com",
                PhoneNumber = "0599555555"
            });
    }

    private static void SeedTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Table>().HasData(
            new
            {
                TableId = 1,
                RestaurantId = 1,
                Capacity = 4
            },
            new
            {
                TableId = 2,
                RestaurantId = 2,
                Capacity = 6
            },
            new
            {
                TableId = 3,
                RestaurantId = 3,
                Capacity = 8
            },
            new
            {
                TableId = 4,
                RestaurantId = 4,
                Capacity = 2
            },
            new
            {
                TableId = 5,
                RestaurantId = 5,
                Capacity = 10
            });
    }

    private static void SeedEmployees(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().HasData(
            new
            {
                EmployeeId = 1,
                RestaurantId = 1,
                FirstName = "Ali",
                LastName = "Hamdan",
                Position = "Manager"
            },
            new
            {
                EmployeeId = 2,
                RestaurantId = 2,
                FirstName = "Maya",
                LastName = "Saeed",
                Position = "Waiter"
            },
            new
            {
                EmployeeId = 3,
                RestaurantId = 3,
                FirstName = "Kareem",
                LastName = "Awad",
                Position = "Cashier"
            },
            new
            {
                EmployeeId = 4,
                RestaurantId = 4,
                FirstName = "Noor",
                LastName = "Jaber",
                Position = "Manager"
            },
            new
            {
                EmployeeId = 5,
                RestaurantId = 5,
                FirstName = "Tariq",
                LastName = "Hasan",
                Position = "Waiter"
            });
    }

    private static void SeedMenuItems(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MenuItem>().HasData(
            new
            {
                ItemId = 1,
                RestaurantId = 1,
                Name = "Classic Burger",
                Description = "Beef burger with cheese and vegetables",
                Price = 12.50m
            },
            new
            {
                ItemId = 2,
                RestaurantId = 2,
                Name = "Margherita Pizza",
                Description = "Pizza with tomato sauce and mozzarella",
                Price = 18.00m
            },
            new
            {
                ItemId = 3,
                RestaurantId = 3,
                Name = "Chicken Pasta",
                Description = "Pasta with chicken and cream sauce",
                Price = 15.75m
            },
            new
            {
                ItemId = 4,
                RestaurantId = 4,
                Name = "Garden Salad",
                Description = "Fresh vegetables with house dressing",
                Price = 9.25m
            },
            new
            {
                ItemId = 5,
                RestaurantId = 5,
                Name = "Grilled Steak",
                Description = "Grilled beef steak with vegetables",
                Price = 30.00m
            });
    }

    private static void SeedReservations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reservation>().HasData(
            new
            {
                ReservationId = 1,
                CustomerId = 1,
                RestaurantId = 1,
                TableId = 1,
                ReservationDate = new DateTime(2026, 8, 10, 18, 0, 0),
                PartySize = 2
            },
            new
            {
                ReservationId = 2,
                CustomerId = 2,
                RestaurantId = 2,
                TableId = 2,
                ReservationDate = new DateTime(2026, 8, 11, 19, 0, 0),
                PartySize = 5
            },
            new
            {
                ReservationId = 3,
                CustomerId = 3,
                RestaurantId = 3,
                TableId = 3,
                ReservationDate = new DateTime(2026, 8, 12, 20, 0, 0),
                PartySize = 6
            },
            new
            {
                ReservationId = 4,
                CustomerId = 4,
                RestaurantId = 4,
                TableId = 4,
                ReservationDate = new DateTime(2026, 8, 13, 17, 30, 0),
                PartySize = 2
            },
            new
            {
                ReservationId = 5,
                CustomerId = 5,
                RestaurantId = 5,
                TableId = 5,
                ReservationDate = new DateTime(2026, 8, 14, 21, 0, 0),
                PartySize = 8
            });
    }

    private static void SeedOrders(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().HasData(
            new
            {
                OrderId = 1,
                ReservationId = 1,
                EmployeeId = 1,
                OrderDate = new DateTime(2026, 8, 10, 18, 15, 0),
                TotalAmount = 25.00m
            },
            new
            {
                OrderId = 2,
                ReservationId = 2,
                EmployeeId = 2,
                OrderDate = new DateTime(2026, 8, 11, 19, 20, 0),
                TotalAmount = 18.00m
            },
            new
            {
                OrderId = 3,
                ReservationId = 3,
                EmployeeId = 3,
                OrderDate = new DateTime(2026, 8, 12, 20, 15, 0),
                TotalAmount = 31.50m
            },
            new
            {
                OrderId = 4,
                ReservationId = 4,
                EmployeeId = 4,
                OrderDate = new DateTime(2026, 8, 13, 17, 45, 0),
                TotalAmount = 27.75m
            },
            new
            {
                OrderId = 5,
                ReservationId = 5,
                EmployeeId = 5,
                OrderDate = new DateTime(2026, 8, 14, 21, 30, 0),
                TotalAmount = 30.00m
            });
    }

    private static void SeedOrderItems(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderItem>().HasData(
            new
            {
                OrderItemId = 1,
                OrderId = 1,
                ItemId = 1,
                Quantity = 2
            },
            new
            {
                OrderItemId = 2,
                OrderId = 2,
                ItemId = 2,
                Quantity = 1
            },
            new
            {
                OrderItemId = 3,
                OrderId = 3,
                ItemId = 3,
                Quantity = 2
            },
            new
            {
                OrderItemId = 4,
                OrderId = 4,
                ItemId = 4,
                Quantity = 3
            },
            new
            {
                OrderItemId = 5,
                OrderId = 5,
                ItemId = 5,
                Quantity = 1
            });
    }
}