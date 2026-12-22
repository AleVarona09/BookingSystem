using BookingSystem.Application.Abstractions;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>( options => options
    .UseNpgsql( builder.Configuration.GetConnectionString( "Default" ) )
    .UseSnakeCaseNamingConvention() );

builder.Services.AddScoped<IAppDbContext>( sp => sp.GetRequiredService<AppDbContext>() );

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet( "/health/db", async ( AppDbContext db, CancellationToken ct ) =>
    await db.Database.CanConnectAsync( ct )
        ? Results.Ok( new
        {
            database = "ok"
        } )
        : Results.StatusCode( StatusCodes.Status503ServiceUnavailable ) );

app.Run();
