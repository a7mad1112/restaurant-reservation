using RestaurantReservation.API.Contracts.Employees;
using RestaurantReservation.Db.Repositories;

namespace RestaurantReservation.API.Endpoints;

public static class EmployeeEndpoints
{
    public static RouteGroupBuilder MapEmployeeEndpoints(
        this IEndpointRouteBuilder routes)
    {
        var group = routes
            .MapGroup("/api/employees")
            .RequireAuthorization();

        group.MapGet("/managers", GetManagers)
            .WithSummary("Get all managers")
            .WithDescription("Retrieves a list of all employees who are managers, including their restaurant details.")
            .Produces<List<ManagerResponse>>(StatusCodes.Status200OK)
            .WithOpenApi();

        group.MapGet(
            "/{employeeId:int:min(1)}/average-order-amount",
            GetAverageOrderAmount)
            .WithSummary("Get average order amount for an employee")
            .WithDescription("Calculates and returns the average amount of orders processed by a specific employee.")
            .Produces<AverageOrderAmountResponse>(StatusCodes.Status200OK)
            .WithOpenApi();

        return group;
    }

    private static async Task<IResult> GetManagers(
        EmployeeRepository repository,
        CancellationToken cancellationToken)
    {
        var managers =
            await repository.ListManagersAsync(cancellationToken);

        var response = managers
            .Select(employee => new ManagerResponse(
                employee.EmployeeId,
                employee.FirstName,
                employee.LastName,
                employee.Position,
                employee.RestaurantId,
                employee.Restaurant.Name))
            .ToList();

        return Results.Ok(response);
    }

    private static async Task<IResult> GetAverageOrderAmount(
        int employeeId,
        EmployeeRepository repository,
        CancellationToken cancellationToken)
    {
        var averageOrderAmount =
            await repository.CalculateAverageOrderAmountAsync(
                employeeId,
                cancellationToken);

        return Results.Ok(
            new AverageOrderAmountResponse(
                employeeId,
                averageOrderAmount));
    }
}

// create jwt token:
// dotnet user-jwts create --project RestaurantReservation.API/RestaurantReservation.API.csproj --name api-tester