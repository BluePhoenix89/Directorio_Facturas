using Directorio.Domain.Repositories;
using Directorio.Domain.Services;
using Directorio.Infrastructure.Data;
using Directorio.Infrastructure.Repositories;
using Directorio.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Logging a consola (por defecto ya sale en Output/Consola cuando corres desde VS)
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// SQLite embebida
var dbFile = builder.Configuration["Database:FileName"] ?? "directorio.db";
builder.Services.AddDbContext<DirectorioDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbFile}"));

// Repository Design Pattern
builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();
builder.Services.AddScoped<IFacturaRepository, FacturaRepository>();

// Servicios de negocio
builder.Services.AddScoped<IDirectorioService, DirectorioService>();
builder.Services.AddScoped<IVentasService, VentasService>();

var app = builder.Build();

// Crea la base si no existe
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DirectorioDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
