using System;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookingSystem.Infrastructure.Persistence;

/// <summary>
/// Solo para `dotnet ef` (migraciones). Usa el rol booking_migrator, dueño de las tablas.
/// La API usa booking_app (sin permisos de DDL), configurado en ConnectionStrings:Default.
/// </summary>
internal sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext( string[] args )
    {
        DotNetEnv.Env.TraversePath().Load();

        var port = Environment.GetEnvironmentVariable( "POSTGRES_PORT" ) ?? "5432";
        var password = Environment.GetEnvironmentVariable( "MIGRATOR_PASSWORD" );

        var connection = Environment.GetEnvironmentVariable( "BOOKING_MIGRATOR_CONNECTION" )
            ?? $"Host=localhost;Port={port};Database=bookingsystem;Username=booking_migrator;Password={password}";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql( connection )
            .UseSnakeCaseNamingConvention()
            .Options;

        return new AppDbContext( options );
    }
}
