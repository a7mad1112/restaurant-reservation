using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Repositories;
using RestaurantReservation.Demo;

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

                services.AddDbContext<RestaurantReservationDbContext>(options =>
                    options.UseSqlServer(connectionString));

                services.AddScoped<CustomerRepository>();
                services.AddScoped<RestaurantRepository>();
                services.AddScoped<TableRepository>();
                services.AddScoped<ReservationRepository>();
                services.AddScoped<EmployeeRepository>();
                services.AddScoped<MenuItemRepository>();
                services.AddScoped<OrderRepository>();
                services.AddScoped<OrderItemRepository>();
                services.AddScoped<ConsoleDemoRunner>();
            });
    }

    private static async Task Main(string[] args)
    {
        using IHost host =
            CreateHostBuilder(args).Build();

        using IServiceScope scope =
            host.Services.CreateScope();

        ConsoleDemoRunner demoRunner =
            scope.ServiceProvider
                .GetRequiredService<ConsoleDemoRunner>();

        try
        {
            await demoRunner.RunAsync();
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine();
            Console.Error.WriteLine(
                "The demonstration failed:");

            Console.Error.WriteLine(
                exception.Message);

            Environment.ExitCode = 1;
        }
    }
}