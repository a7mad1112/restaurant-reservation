using Grpc.Core;
using Google.Protobuf.WellKnownTypes;
using RestaurantReservation.API.Protos;
using RestaurantReservation.Db.Repositories;
using RestaurantReservation.Db.Models;
using Microsoft.EntityFrameworkCore;

namespace RestaurantReservation.API.Services;

public class ReservationGrpcService : ReservationService.ReservationServiceBase
{
    private readonly ReservationRepository _repository;
    private readonly ILogger<ReservationGrpcService> _logger;

    public ReservationGrpcService(ReservationRepository repository, ILogger<ReservationGrpcService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public override async Task<ReservationListResponse> GetAll(Empty request, ServerCallContext context)
    {
        var reservations = await _repository.GetAllAsync(context.CancellationToken);
        
        var response = new ReservationListResponse();
        response.Reservations.AddRange(reservations.Select(r => new ReservationResponse
        {
            ReservationId = r.ReservationId,
            CustomerId = r.CustomerId,
            RestaurantId = r.RestaurantId,
            TableId = r.TableId,
            ReservationDate = Timestamp.FromDateTime(DateTime.SpecifyKind(r.ReservationDate, DateTimeKind.Utc)),
            PartySize = r.PartySize
        }));

        return response;
    }

    public override async Task<ReservationResponse> GetById(ReservationIdRequest request, ServerCallContext context)
    {
        var reservation = await _repository.GetByIdAsync(request.ReservationId, context.CancellationToken);
        
        if (reservation == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Reservation with ID {request.ReservationId} not found."));
        }

        return new ReservationResponse
        {
            ReservationId = reservation.ReservationId,
            CustomerId = reservation.CustomerId,
            RestaurantId = reservation.RestaurantId,
            TableId = reservation.TableId,
            ReservationDate = Timestamp.FromDateTime(DateTime.SpecifyKind(reservation.ReservationDate, DateTimeKind.Utc)),
            PartySize = reservation.PartySize
        };
    }

    public override async Task<ReservationResponse> Create(CreateReservationRequest request, ServerCallContext context)
    {
        if (request.CustomerId <= 0 || request.RestaurantId <= 0 || request.TableId <= 0 || request.PartySize <= 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "IDs and PartySize must be greater than 0."));
        }

        var reservation = new Reservation
        {
            CustomerId = request.CustomerId,
            RestaurantId = request.RestaurantId,
            TableId = request.TableId,
            ReservationDate = request.ReservationDate.ToDateTime(),
            PartySize = request.PartySize
        };

        var created = await _repository.CreateAsync(reservation, context.CancellationToken);

        return new ReservationResponse
        {
            ReservationId = created.ReservationId,
            CustomerId = created.CustomerId,
            RestaurantId = created.RestaurantId,
            TableId = created.TableId,
            ReservationDate = Timestamp.FromDateTime(DateTime.SpecifyKind(created.ReservationDate, DateTimeKind.Utc)),
            PartySize = created.PartySize
        };
    }

    public override async Task<Empty> Update(UpdateReservationRequest request, ServerCallContext context)
    {
        if (request.CustomerId <= 0 || request.RestaurantId <= 0 || request.TableId <= 0 || request.PartySize <= 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "IDs and PartySize must be greater than 0."));
        }

        var reservation = new Reservation
        {
            ReservationId = request.ReservationId,
            CustomerId = request.CustomerId,
            RestaurantId = request.RestaurantId,
            TableId = request.TableId,
            ReservationDate = request.ReservationDate.ToDateTime(),
            PartySize = request.PartySize
        };

        var updated = await _repository.UpdateAsync(reservation, context.CancellationToken);
        
        if (!updated)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Reservation with ID {request.ReservationId} not found."));
        }

        return new Empty();
    }

    public override async Task<Empty> Delete(ReservationIdRequest request, ServerCallContext context)
    {
        try
        {
            var deleted = await _repository.DeleteAsync(request.ReservationId, context.CancellationToken);
            if (!deleted)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Reservation with ID {request.ReservationId} not found."));
            }
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to delete reservation {Id}", request.ReservationId);
            throw new RpcException(new Status(StatusCode.Aborted, "The operation could not be completed due to a data conflict or constraint violation."));
        }

        return new Empty();
    }
}
