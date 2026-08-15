using Microsoft.AspNetCore.Mvc;
using RestaurantReservation.API.Contracts.Reservations;
using RestaurantReservation.API.Filters;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Repositories;

namespace RestaurantReservation.API.Endpoints;

public static class ReservationEndpoints
{
    public static RouteGroupBuilder MapReservationEndpoints(
        this IEndpointRouteBuilder routes)
    {
        var group = routes
            .MapGroup("/api/reservations")
            .RequireAuthorization();

        group.MapGet("/", GetAllReservations);
        group.MapGet("/{reservationId:int}", GetReservationById);
        
        group.MapPost("/", CreateReservation)
            .AddEndpointFilter<ValidationFilter<ReservationRequest>>();
            
        group.MapPut("/{reservationId:int}", UpdateReservation)
            .AddEndpointFilter<ValidationFilter<ReservationRequest>>();
            
        group.MapDelete("/{reservationId:int}", DeleteReservation);
        group.MapGet(
            "/customer/{customerId:int:min(1)}",
            GetReservationsByCustomer);

        group.MapGet(
            "/{reservationId:int:min(1)}/orders",
            GetOrdersAndMenuItems);

        group.MapGet(
            "/{reservationId:int:min(1)}/menu-items",
            GetOrderedMenuItems);
        return group;
    }

    private static async Task<IResult> GetAllReservations(
        ReservationRepository repository,
        CancellationToken cancellationToken)
    {
        var reservations =
            await repository.GetAllAsync(cancellationToken);

        var response = reservations
            .Select(ToResponse)
            .ToList();

        return Results.Ok(response);
    }

    private static async Task<IResult> GetReservationById(
        int reservationId,
        ReservationRepository repository,
        CancellationToken cancellationToken)
    {
        var reservation =
            await repository.GetByIdAsync(
                reservationId,
                cancellationToken);

        return reservation is null
            ? Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Reservation not found", detail: $"Reservation with ID {reservationId} was not found.")
            : Results.Ok(ToResponse(reservation));
    }

    private static async Task<IResult> CreateReservation(
        ReservationRequest request,
        ReservationRepository repository,
        CancellationToken cancellationToken)
    {
        var reservation = new Reservation
        {
            CustomerId = request.CustomerId,
            RestaurantId = request.RestaurantId,
            TableId = request.TableId,
            ReservationDate = request.ReservationDate,
            PartySize = request.PartySize
        };

        var createdReservation =
            await repository.CreateAsync(
                reservation,
                cancellationToken);

        return Results.Created(
            $"/api/reservations/{createdReservation.ReservationId}",
            ToResponse(createdReservation));
    }

    private static async Task<IResult> UpdateReservation(
        int reservationId,
        ReservationRequest request,
        ReservationRepository repository,
        CancellationToken cancellationToken)
    {
        var reservation = new Reservation
        {
            ReservationId = reservationId,
            CustomerId = request.CustomerId,
            RestaurantId = request.RestaurantId,
            TableId = request.TableId,
            ReservationDate = request.ReservationDate,
            PartySize = request.PartySize
        };

        var updated =
            await repository.UpdateAsync(
                reservation,
                cancellationToken);

        return updated
            ? Results.NoContent()
            : Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Reservation not found", detail: $"Reservation with ID {reservationId} was not found.");
    }

    private static async Task<IResult> DeleteReservation(
        int reservationId,
        ReservationRepository repository,
        CancellationToken cancellationToken)
    {
        var deleted =
            await repository.DeleteAsync(
                reservationId,
                cancellationToken);

        return deleted
            ? Results.NoContent()
            : Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Reservation not found", detail: $"Reservation with ID {reservationId} was not found.");
    }

    private static ReservationResponse ToResponse(
        Reservation reservation)
    {
        return new ReservationResponse(
            reservation.ReservationId,
            reservation.CustomerId,
            reservation.RestaurantId,
            reservation.TableId,
            reservation.ReservationDate,
            reservation.PartySize);
    }

    private static async Task<IResult> GetReservationsByCustomer(
        int customerId,
        ReservationRepository repository,
        CancellationToken cancellationToken)
    {
        var reservations =
            await repository.GetReservationsByCustomerAsync(
                customerId,
                cancellationToken);

        var response = reservations
            .Select(ToResponse)
            .ToList();

        return Results.Ok(response);
    }

    private static async Task<IResult> GetOrdersAndMenuItems(
        int reservationId,
        OrderRepository repository,
        CancellationToken cancellationToken)
    {
        var orders =
            await repository.ListOrdersAndMenuItemsAsync(
                reservationId,
                cancellationToken);

        return Results.Ok(orders);
    }

    private static async Task<IResult> GetOrderedMenuItems(
        int reservationId,
        OrderRepository repository,
        CancellationToken cancellationToken)
    {
        var menuItems =
            await repository.ListOrderedMenuItemsAsync(
                reservationId,
                cancellationToken);

        return Results.Ok(menuItems);
    }
}