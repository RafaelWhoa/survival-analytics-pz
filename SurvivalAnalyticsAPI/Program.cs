using Microsoft.EntityFrameworkCore;
using SurvivalAnalyticsAPI.Models;
using SurvivalAnalyticsAPI.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AnalyticsDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
});

var app = builder.Build();

var playerEvents = app.MapGroup("/api/events/player");

playerEvents.MapPost("/status", async (
    PlayerStatusDto dto,
    AnalyticsDbContext db
) =>
{
    var entity = new GameEvent
    {
        Username = dto.Username,
        SteamId = dto.SteamId,
        SessionId = dto.SessionId,
        Timestamp = DateTimeOffset.FromUnixTimeSeconds(dto.Timestamp).UtcDateTime,
        Health = dto.Health,
        Hunger = dto.Hunger,
        Thirst = dto.Thirst,
        Stress = dto.Stress,
        Fatigue = dto.Fatigue,
        HoursSurvived = dto.HoursSurvived,

        X = dto.X,
        Y = dto.Y,
        Z = dto.Z
    };

    db.Events.Add(entity);
    await db.SaveChangesAsync();

    return Results.Ok();
});

app.Run();
