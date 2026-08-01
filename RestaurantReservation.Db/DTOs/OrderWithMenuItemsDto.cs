namespace RestaurantReservation.Db.DTOs;

public class OrderWithMenuItemsDto
{
    public int OrderId { get; set; }
    public int ReservationId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;

    public List<OrderMenuItemDto> MenuItems { get; set; } =
        new List<OrderMenuItemDto>();
}