using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Context;
using Project5ApiSoccer.WebApi.Dtos.FixtureDtos;
using Project5ApiSoccer.WebApi.Entities;
using Project5ApiSoccer.WebApi.Enums;

namespace Project5ApiSoccer.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FixturesController : ControllerBase
    {
        private readonly ApiContext _context;

        public FixturesController(ApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> FixtureList(
            [FromQuery] int? weekNumber,
            [FromQuery] MatchStatus? status,
            [FromQuery] int? seasonId)
        {
            if (weekNumber.HasValue &&
                (weekNumber.Value < 1 || weekNumber.Value > 38))
            {
                return BadRequest("Hafta 1 ile 38 arasında olmalıdır.");
            }

            if (status.HasValue &&
                !Enum.IsDefined(typeof(MatchStatus), status.Value))
            {
                return BadRequest("Geçersiz maç durumu.");
            }

            var query = _context.Fixtures.AsQueryable();

            if (seasonId.HasValue)
            {
                if (seasonId.Value < 1)
                {
                    return BadRequest("Geçerli bir sezon seçilmelidir.");
                }

                var seasonExists = await _context.Seasons
                    .AnyAsync(season => season.SeasonId == seasonId.Value);

                if (!seasonExists)
                {
                    return NotFound("Sezon bulunamadı.");
                }

                query = query.Where(fixture =>
                    fixture.SeasonId == seasonId.Value);
            }

            if (weekNumber.HasValue)
            {
                query = query.Where(fixture =>
                    fixture.WeekNumber == weekNumber.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(fixture =>
                    fixture.Status == status.Value);
            }

            var fixtures = await query
                .OrderBy(fixture => fixture.WeekNumber)
                .ThenBy(fixture => fixture.MatchDate)
                .Select(fixture => new ResultFixtureDto
                {
                    FixtureId = fixture.FixtureId,
                    WeekNumber = fixture.WeekNumber,

                    HomeTeamId = fixture.HomeTeamId,
                    AwayTeamId = fixture.AwayTeamId,

                    HomeTeamName = fixture.HomeTeam.TeamName,
                    AwayTeamName = fixture.AwayTeam.TeamName,

                    HomeTeamLogoUrl = fixture.HomeTeam.LogoUrl,
                    AwayTeamLogoUrl = fixture.AwayTeam.LogoUrl,

                    HomeHalfTimeScore = fixture.HomeHalfTimeScore,
                    AwayHalfTimeScore = fixture.AwayHalfTimeScore,

                    HomeFullTimeScore = fixture.HomeFullTimeScore,
                    AwayFullTimeScore = fixture.AwayFullTimeScore,

                    StadiumName = fixture.StadiumName,
                    MatchDate = fixture.MatchDate,
                    ImageUrl = fixture.ImageUrl,
                    Status = fixture.Status


                })
                .ToListAsync();

            return Ok(fixtures);
        }
        [HttpPost]
        public async Task<IActionResult> CreateFixture(
            CreateFixtureDto createFixtureDto)
        {
            var seasonExists = await _context.Seasons
    .AnyAsync(season => season.SeasonId == createFixtureDto.SeasonId);

            if (!seasonExists)
            {
                return BadRequest("Seçilen sezon bulunamadı.");
            }

            var homeTeamExists = await _context.Teams
                .AnyAsync(team => team.TeamId == createFixtureDto.HomeTeamId);

            if (!homeTeamExists)
            {
                return BadRequest("Ev sahibi takım bulunamadı.");
            }

            var awayTeamExists = await _context.Teams
                .AnyAsync(team => team.TeamId == createFixtureDto.AwayTeamId);

            if (!awayTeamExists)
            {
                return BadRequest("Deplasman takımı bulunamadı.");
            }

            var fixture = new Fixture
            {
                SeasonId = createFixtureDto.SeasonId,
                WeekNumber = createFixtureDto.WeekNumber,
                HomeTeamId = createFixtureDto.HomeTeamId,
                AwayTeamId = createFixtureDto.AwayTeamId,
                HomeHalfTimeScore = createFixtureDto.HomeHalfTimeScore,
                AwayHalfTimeScore = createFixtureDto.AwayHalfTimeScore,
                HomeFullTimeScore = createFixtureDto.HomeFullTimeScore,
                AwayFullTimeScore = createFixtureDto.AwayFullTimeScore,
                StadiumName = createFixtureDto.StadiumName,
                MatchDate = createFixtureDto.MatchDate!.Value,
                ImageUrl = createFixtureDto.ImageUrl ?? string.Empty,

                Status = createFixtureDto.Status

            };

            _context.Fixtures.Add(fixture);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                fixture.FixtureId,
                Message = "Maç başarıyla eklendi."
            });
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetFixtureById(int id)
        {
            var fixture = await _context.Fixtures
                .Where(fixture => fixture.FixtureId == id)
                .Select(fixture => new ResultFixtureDto
                {
                    FixtureId = fixture.FixtureId,
                    WeekNumber = fixture.WeekNumber,

                    HomeTeamId = fixture.HomeTeamId,
                    AwayTeamId = fixture.AwayTeamId,

                    HomeTeamName = fixture.HomeTeam.TeamName,
                    AwayTeamName = fixture.AwayTeam.TeamName,

                    HomeTeamLogoUrl = fixture.HomeTeam.LogoUrl,
                    AwayTeamLogoUrl = fixture.AwayTeam.LogoUrl,

                    HomeHalfTimeScore = fixture.HomeHalfTimeScore,
                    AwayHalfTimeScore = fixture.AwayHalfTimeScore,

                    HomeFullTimeScore = fixture.HomeFullTimeScore,
                    AwayFullTimeScore = fixture.AwayFullTimeScore,

                    StadiumName = fixture.StadiumName,
                    MatchDate = fixture.MatchDate,
                    ImageUrl = fixture.ImageUrl,
                    Status = fixture.Status
                })
                .FirstOrDefaultAsync();

            if (fixture == null)
            {
                return NotFound("Maç bulunamadı.");
            }

            return Ok(fixture);
        }
    }
}