using Microsoft.EntityFrameworkCore;
using RestaurantReservation.API.Endpoints;
using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
var connectionString = builder.Configuration
                           .GetConnectionString("RestaurantReservationCore")
                       ?? throw new InvalidOperationException(
                           "Connection string 'RestaurantReservationCore' was not found.");

builder.Services.AddDbContext<RestaurantReservationDbContext>(options => options.UseSqlServer(connectionString));

// Repositories
builder.Services.AddScoped<ReservationRepository>();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Endpoints
app.MapReservationEndpoints();

app.Run();