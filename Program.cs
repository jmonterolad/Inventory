using Scalar.AspNetCore;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventario.Application.Interfaces;
using Inventario.Infrastructure.Persistence;
using Inventario.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=inventario.db"));

// CQRS — MediatR registra todos los Handlers automáticamente
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Auditoría
builder.Services.AddScoped<IAuditService, AuditService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Crear la BD automáticamente si no existe
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();