using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models; // Para o OpenApiInfo
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Quick_Dish.Models;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURAÇÃO DE CONEXÃO ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("A Connection String 'DefaultConnection' não foi encontrada. Você rodou 'dotnet user-secrets set'?");
}

builder.Services.AddDbContext<DemoDbContext>(options =>
    options.UseMySql(connectionString,
    ServerVersion.AutoDetect(connectionString))
);

// --- 2. REGISTRO DE SERVIÇOS ---
builder.Services.AddControllers();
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
