using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RestaurantReservation.Db.Data;

namespace RestaurantReservation;

internal static class Program
{
    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                string connectionString = context.Configuration
                    .GetConnectionString("RestaurantReservationCore")
                    ?? throw new InvalidOperationException(
                        "Connection string 'RestaurantReservationCore' was not found.");

                services.AddDbContext<RestaurantReservationDbContext>(
                    options => options.UseSqlServer(connectionString));
            });
    }

    private static async Task Main(string[] args)
    {
        using IHost host = CreateHostBuilder(args).Build();

        Console.WriteLine("Restaurant Reservation System");

        await Task.CompletedTask;
    }
}