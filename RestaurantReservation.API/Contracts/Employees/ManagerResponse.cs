namespace RestaurantReservation.API.Contracts.Employees;

public sealed record ManagerResponse(
    int EmployeeId,
    string FirstName,
    string LastName,
    string Position,
    int RestaurantId,
    string RestaurantName);