using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.API.Endpoints;
using RestaurantReservation.API.Middleware;
using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Database
var connectionString = builder.Configuration
                           .GetConnectionString("RestaurantReservationCore")
                       ?? throw new InvalidOperationException(
                           "Connection string 'RestaurantReservationCore' was not found.");

builder.Services.AddDbContext<RestaurantReservationDbContext>(options => options.UseSqlServer(connectionString));

// Repositories
builder.Services.AddScoped<ReservationRepository>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<OrderRepository>();

// Authentication / Authorization
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddAuthorization();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Endpoints
app.MapReservationEndpoints();
app.MapEmployeeEndpoints();

app.Run();