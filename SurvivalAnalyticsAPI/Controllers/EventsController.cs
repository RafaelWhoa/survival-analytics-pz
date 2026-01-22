using Microsoft.AspNetCore.Mvc;
using SurvivalAnalyticsAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace SurvivalAnalyticsAPI.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : Controller
    {
        private readonly AnalyticsDbContext _db;

        public EventsController(AnalyticsDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Recieve([FromBody] EventDto dto)
        {
            var entity = new GameEvent
            {
                EventTypeFilter = dto.EventType,
                Username = dto.Username,
                SteamId = dto.SteamId,
                Timestamp = dto.Timestamp,
                X = dto.X,
                Y = dto.Y,
                Z = dto.Z,
                Health = dto.Health,
                HoursSurvived = dto.HoursSurvived
            };

            _db.Events.Add(entity);
            await _db.SaveChangesAsync();

            return Ok();
        }
    }
}
