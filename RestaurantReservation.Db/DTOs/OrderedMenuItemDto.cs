namespace RestaurantReservation.Db.DTOs;

public class OrderedMenuItemDto
{
    public int ItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalAmount { get; set; }
}