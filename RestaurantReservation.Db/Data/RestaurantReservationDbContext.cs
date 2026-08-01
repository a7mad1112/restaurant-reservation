using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Data.Seed;
using RestaurantReservation.Db.Views;

namespace RestaurantReservation.Db.Data;

public sealed class RestaurantReservationDbContext : DbContext
{
    public RestaurantReservationDbContext(
        DbContextOptions<RestaurantReservationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    public DbSet<Table> Tables => Set<Table>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<MenuItem> MenuItems => Set<MenuItem>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<ReservationDetailsView> ReservationDetails =>
        Set<ReservationDetailsView>();

    public DbSet<EmployeeRestaurantDetailsView>
        EmployeeRestaurantDetails =>
        Set<EmployeeRestaurantDetailsView>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(RestaurantReservationDbContext).Assembly);
        DatabaseSeeder.Seed(modelBuilder);
    }
}