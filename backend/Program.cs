using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Infrastructure.Repositories;
using Quick_Dish.Models;
using System.Text.Json;
using Quick_Dish.Utilities;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Did you run 'dotnet user-secrets set'?");
}

builder.Services.AddDbContext<DemoDbContext>(options =>
    options.UseMySql(connectionString,
    ServerVersion.AutoDetect(connectionString))
);
builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
builder.Services.AddScoped<Quick_Dish.Application.Services.IOrdersService, Quick_Dish.Application.Services.OrdersService>();
builder.Services.AddScoped<Quick_Dish.Application.Services.IReservationsService, Quick_Dish.Application.Services.ReservationsService>();
builder.Services.AddScoped<Quick_Dish.Application.Services.IAuthService, Quick_Dish.Application.Services.AuthService>();
builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower;
    options.JsonSerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.Converters.Add(new DecimalJsonConverter());
    options.JsonSerializerOptions.Converters.Add(new NullableDecimalJsonConverter());
});
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
    ?? new[] { "http://localhost:8080", "http://localhost:8081" };
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Quick Dish API", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("frontend");
app.UseAuthorization();
app.MapControllers(); 

app.MapGet("/test-db", async ([FromServices] DemoDbContext context) =>
{
    try
    {
        await context.Database.CanConnectAsync();
        return Results.Ok("SUCESSO! A API conectou no banco de dados!");
    }
    catch (Exception ex)
    {
        return Results.Problem($"FALHA AO CONECTAR: {ex.Message}");
    }
});

app.Run();
