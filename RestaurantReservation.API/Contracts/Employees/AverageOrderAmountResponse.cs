namespace RestaurantReservation.API.Contracts.Employees;

public sealed record AverageOrderAmountResponse(
    int EmployeeId,
    decimal? AverageOrderAmount);