using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Context;
using Project5ApiSoccer.WebApi.Dtos.MatchStatisticDtos;
using Project5ApiSoccer.WebApi.Entities;

namespace Project5ApiSoccer.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchStatisticsController : ControllerBase
    {
        private readonly ApiContext _context;

        public MatchStatisticsController(ApiContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMatchStatistic(
            CreateMatchStatisticDto createMatchStatisticDto)
        {
            var fixtureExists = await _context.Fixtures
                .AnyAsync(fixture =>
                    fixture.FixtureId == createMatchStatisticDto.FixtureId);

            if (!fixtureExists)
            {
                return NotFound("Maç bulunamadı.");
            }

            var statisticExists = await _context.MatchStatistics
                .AnyAsync(statistic =>
                    statistic.FixtureId == createMatchStatisticDto.FixtureId);

            if (statisticExists)
            {
                return Conflict("Bu maçın istatistikleri zaten eklenmiş.");
            }

            var statistic = new MatchStatistic
            {
                FixtureId = createMatchStatisticDto.FixtureId,
                HomePossession = createMatchStatisticDto.HomePossession,
                AwayPossession = createMatchStatisticDto.AwayPossession,
                HomeTotalShots = createMatchStatisticDto.HomeTotalShots,
                AwayTotalShots = createMatchStatisticDto.AwayTotalShots,
                HomeShotsOnTarget = createMatchStatisticDto.HomeShotsOnTarget,
                AwayShotsOnTarget = createMatchStatisticDto.AwayShotsOnTarget,
                HomeCorners = createMatchStatisticDto.HomeCorners,
                AwayCorners = createMatchStatisticDto.AwayCorners,
                HomeFouls = createMatchStatisticDto.HomeFouls,
                AwayFouls = createMatchStatisticDto.AwayFouls
            };

            _context.MatchStatistics.Add(statistic);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                statistic.MatchStatisticId,
                Message = "Maç istatistikleri başarıyla eklendi."
            });
        }
        [HttpGet("ByFixture/{fixtureId:int}")]
        public async Task<IActionResult> GetStatisticsByFixture(int fixtureId)
        {
            var fixtureExists = await _context.Fixtures
                .AnyAsync(fixture => fixture.FixtureId == fixtureId);

            if (!fixtureExists)
            {
                return NotFound("Maç bulunamadı.");
            }

            var statistic = await _context.MatchStatistics
                .Where(statistic => statistic.FixtureId == fixtureId)
                .Select(statistic => new ResultMatchStatisticDto
                {
                    MatchStatisticId = statistic.MatchStatisticId,
                    FixtureId = statistic.FixtureId,
                    HomePossession = statistic.HomePossession,
                    AwayPossession = statistic.AwayPossession,
                    HomeTotalShots = statistic.HomeTotalShots,
                    AwayTotalShots = statistic.AwayTotalShots,
                    HomeShotsOnTarget = statistic.HomeShotsOnTarget,
                    AwayShotsOnTarget = statistic.AwayShotsOnTarget,
                    HomeCorners = statistic.HomeCorners,
                    AwayCorners = statistic.AwayCorners,
                    HomeFouls = statistic.HomeFouls,
                    AwayFouls = statistic.AwayFouls
                })
                .FirstOrDefaultAsync();

            if (statistic == null)
            {
                return NoContent();
            }

            return Ok(statistic);
        }
    }
}