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

        group.MapGet("/", GetAllReservations)
            .WithSummary("Get all reservations")
            .WithDescription("Retrieves a list of all restaurant reservations.")
            .Produces<List<ReservationResponse>>(StatusCodes.Status200OK)
            .WithOpenApi();

        group.MapGet("/{reservationId:int}", GetReservationById)
            .WithSummary("Get a reservation by ID")
            .WithDescription("Retrieves the details of a specific reservation.")
            .Produces<ReservationResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .WithOpenApi();
        
        group.MapPost("/", CreateReservation)
            .AddEndpointFilter<ValidationFilter<ReservationRequest>>()
            .WithSummary("Create a new reservation")
            .WithDescription("Creates a new reservation with the given details.")
            .Produces<ReservationResponse>(StatusCodes.Status201Created)
            .Produces<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)
            .WithOpenApi();
            
        group.MapPut("/{reservationId:int}", UpdateReservation)
            .AddEndpointFilter<ValidationFilter<ReservationRequest>>()
            .WithSummary("Update a reservation")
            .WithDescription("Updates an existing reservation by its ID.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .WithOpenApi();
            
        group.MapDelete("/{reservationId:int}", DeleteReservation)
            .WithSummary("Delete a reservation")
            .WithDescription("Deletes a specific reservation. Fails if the reservation has associated orders.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
            .WithOpenApi();

        group.MapGet(
            "/customer/{customerId:int:min(1)}",
            GetReservationsByCustomer)
            .WithSummary("Get reservations by customer ID")
            .WithDescription("Retrieves all reservations made by a specific customer.")
            .Produces<List<ReservationResponse>>(StatusCodes.Status200OK)
            .WithOpenApi();

        group.MapGet(
            "/{reservationId:int:min(1)}/orders",
            GetOrdersAndMenuItems)
            .WithSummary("Get orders and menu items for a reservation")
            .WithDescription("Retrieves all orders and their associated menu items for a given reservation.")
            .Produces<List<RestaurantReservation.Db.DTOs.OrderWithMenuItemsDto>>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .WithOpenApi();

        group.MapGet(
            "/{reservationId:int:min(1)}/menu-items",
            GetOrderedMenuItems)
            .WithSummary("Get ordered menu items for a reservation")
            .WithDescription("Retrieves all menu items ordered across all orders for a specific reservation.")
            .Produces<List<RestaurantReservation.Db.DTOs.OrderedMenuItemDto>>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .WithOpenApi();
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