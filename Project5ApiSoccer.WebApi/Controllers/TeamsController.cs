using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Context;
using Project5ApiSoccer.WebApi.Dtos.TeamDtos;
using Project5ApiSoccer.WebApi.Entities;

namespace Project5ApiSoccer.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        private readonly ApiContext _context;

        public TeamsController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> TeamList()
        {
            var teams = await _context.Teams
                .Select(team => new ResultTeamDto
                {
                    TeamId = team.TeamId,
                    TeamName = team.TeamName,
                    LogoUrl = team.LogoUrl
                })
                .ToListAsync();

            return Ok(teams);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeam(CreateTeamDto createTeamDto)
        {
            var team = new Team
            {
                TeamName = createTeamDto.TeamName,
                LogoUrl = createTeamDto.LogoUrl
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            return Ok("Takım başarıyla eklendi.");
        }
    }
}
