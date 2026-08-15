using System.ComponentModel.DataAnnotations;

namespace RestaurantReservation.API.Contracts.Reservations;

public sealed record ReservationRequest(
    [Range(1, int.MaxValue, ErrorMessage = "Customer ID must be greater than 0.")] int CustomerId,
    [Range(1, int.MaxValue, ErrorMessage = "Restaurant ID must be greater than 0.")] int RestaurantId,
    [Range(1, int.MaxValue, ErrorMessage = "Table ID must be greater than 0.")] int TableId,
    [Required] DateTime ReservationDate,
    [Range(1, int.MaxValue, ErrorMessage = "Party size must be greater than 0.")] int PartySize);