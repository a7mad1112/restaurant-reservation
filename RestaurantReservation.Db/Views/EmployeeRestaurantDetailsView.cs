namespace RestaurantReservation.Db.Views;

public class EmployeeRestaurantDetailsView
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string RestaurantAddress { get; set; } = string.Empty;
    public string? RestaurantPhoneNumber { get; set; }
}