using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Context;
using Project5ApiSoccer.WebApi.Dtos.SeasonDtos;

namespace Project5ApiSoccer.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeasonsController : ControllerBase
    {
        private readonly ApiContext _context;

        public SeasonsController(ApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> SeasonList()
        {
            var seasons = await _context.Seasons
                .OrderBy(season => season.SeasonId)
                .Select(season => new ResultSeasonDto
                {
                    SeasonId = season.SeasonId,
                    SeasonName = season.SeasonName
                })
                .ToListAsync();

            return Ok(seasons);
        }
    }
}