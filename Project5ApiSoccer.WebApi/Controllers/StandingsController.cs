using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Context;
using Project5ApiSoccer.WebApi.Dtos.StandingDtos;
using Project5ApiSoccer.WebApi.Enums;

namespace Project5ApiSoccer.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StandingsController : ControllerBase
    {
        private readonly ApiContext _context;

        public StandingsController(ApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetStandings()
        {


            var teams = await _context.Teams
                .Select(team => new
                {
                    team.TeamId,
                    team.TeamName,
                    team.LogoUrl
                })
                .ToListAsync();

            var matches = await _context.Fixtures
                .Where(match =>
                    match.SeasonId == 2 &&
                    match.Status == MatchStatus.Completed &&
                    match.HomeFullTimeScore.HasValue &&
                    match.AwayFullTimeScore.HasValue)
                .Select(match => new
                {
                    match.FixtureId,
                    match.HomeTeamId,
                    match.AwayTeamId,
                    match.HomeFullTimeScore,
                    match.AwayFullTimeScore,
                    match.MatchDate
                })
                .ToListAsync();

            var standings = new List<ResultStandingDto>();

            foreach (var team in teams)
            {
                var teamMatches = matches
                    .Where(match =>
                        match.HomeTeamId == team.TeamId ||
                        match.AwayTeamId == team.TeamId)
                    .OrderBy(match => match.MatchDate)
                    .ThenBy(match => match.FixtureId)
                    .ToList();

                var standing = new ResultStandingDto
                {
                    TeamId = team.TeamId,
                    TeamName = team.TeamName,
                    LogoUrl = team.LogoUrl,
                    Played = teamMatches.Count
                };

                var results = new List<string>();

                foreach (var match in teamMatches)
                {
                    bool isHome = match.HomeTeamId == team.TeamId;

                    int goalsFor = isHome
                        ? match.HomeFullTimeScore!.Value
                        : match.AwayFullTimeScore!.Value;

                    int goalsAgainst = isHome
                        ? match.AwayFullTimeScore!.Value
                        : match.HomeFullTimeScore!.Value;

                    standing.GoalsFor += goalsFor;
                    standing.GoalsAgainst += goalsAgainst;

                    if (goalsFor > goalsAgainst)
                    {
                        standing.Won++;
                        results.Add("W");
                    }
                    else if (goalsFor == goalsAgainst)
                    {
                        standing.Drawn++;
                        results.Add("D");
                    }
                    else
                    {
                        standing.Lost++;
                        results.Add("L");
                    }
                }

                standing.LastFiveForm = results.TakeLast(5).ToList();

                standings.Add(standing);
            }

            var orderedStandings = standings
                .OrderByDescending(standing => standing.Points)
                .ThenByDescending(standing => standing.GoalDifference)
                .ThenByDescending(standing => standing.GoalsFor)
                .ThenBy(standing => standing.TeamName)
                .ThenBy(standing => standing.TeamId)
                .ToList();

            for (int i = 0; i < orderedStandings.Count; i++)
            {
                orderedStandings[i].Position = i + 1;
            }

            return Ok(orderedStandings);
        }
    }
}