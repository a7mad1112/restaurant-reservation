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

        group.MapGet("/managers", GetManagers);

        group.MapGet(
            "/{employeeId:int:min(1)}/average-order-amount",
            GetAverageOrderAmount);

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