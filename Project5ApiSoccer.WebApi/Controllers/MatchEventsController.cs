using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Context;
using Project5ApiSoccer.WebApi.Dtos.MatchEventDtos;
using Project5ApiSoccer.WebApi.Entities;

namespace Project5ApiSoccer.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchEventsController : ControllerBase
    {
        private readonly ApiContext _context;

        public MatchEventsController(ApiContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMatchEvent(CreateMatchEventDto createMatchEventDto)
        {
            var fixture = await _context.Fixtures
                .FirstOrDefaultAsync(f =>
                    f.FixtureId == createMatchEventDto.FixtureId);

            if (fixture == null)
            {
                return NotFound("Maç bulunamadı.");
            }

            if (createMatchEventDto.TeamId != fixture.HomeTeamId &&
                createMatchEventDto.TeamId != fixture.AwayTeamId)
            {
                return BadRequest("Seçilen takım bu maçta yer almıyor.");
            }

            var matchEvent = new MatchEvent
            {
                FixtureId = createMatchEventDto.FixtureId,
                TeamId = createMatchEventDto.TeamId,
                PlayerName = createMatchEventDto.PlayerName.Trim(),
                Minute = createMatchEventDto.Minute,
                AddedMinute = createMatchEventDto.AddedMinute,
                EventType = createMatchEventDto.EventType!.Value,
                IncomingPlayerName =
                    createMatchEventDto.IncomingPlayerName?.Trim()
            };

            _context.MatchEvents.Add(matchEvent);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                matchEvent.MatchEventId,
                Message = "Maç olayı başarıyla eklendi."
            });
        }

        [HttpGet("ByFixture/{fixtureId:int}")]
        public async Task<IActionResult> GetEventsByFixture(int fixtureId)
        {
            var fixtureExists = await _context.Fixtures
                .AnyAsync(fixture => fixture.FixtureId == fixtureId);

            if (!fixtureExists)
            {
                return NotFound("Maç bulunamadı.");
            }

            var events = await _context.MatchEvents
                .Where(matchEvent => matchEvent.FixtureId == fixtureId)
                .OrderBy(matchEvent => matchEvent.Minute)
                .ThenBy(matchEvent => matchEvent.AddedMinute ?? 0)
                .ThenBy(matchEvent => matchEvent.MatchEventId)
                .Select(matchEvent => new ResultMatchEventDto
                {
                    MatchEventId = matchEvent.MatchEventId,
                    FixtureId = matchEvent.FixtureId,
                    TeamId = matchEvent.TeamId,
                    TeamName = matchEvent.Team.TeamName,
                    PlayerName = matchEvent.PlayerName,
                    IncomingPlayerName = matchEvent.IncomingPlayerName,
                    Minute = matchEvent.Minute,
                    AddedMinute = matchEvent.AddedMinute,
                    EventType = matchEvent.EventType
                })
                .ToListAsync();

            return Ok(events);
        }
    }
}