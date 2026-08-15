using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.API.Endpoints;
using RestaurantReservation.API.Middleware;
using RestaurantReservation.API.Services;
using RestaurantReservation.Db.Data;
using RestaurantReservation.Db.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter your JWT token in the text input below.\n\nExample: eyJhbGciOiJIUzI1NiIs..."
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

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
builder.Services.AddGrpc().AddJsonTranscoding();

var app = builder.Build();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Endpoints
// app.MapReservationEndpoints(); // Replaced with gRPC below
app.MapEmployeeEndpoints();
app.MapGrpcService<ReservationGrpcService>();

app.Run();