using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Project5ApiSoccer.WebUI.Dtos.TeamDtos;
using Project5ApiSoccer.WebUI.Models;
using System.Text;
using Project5ApiSoccer.WebUI.Dtos.SeasonDtos;

namespace Project5ApiSoccer.WebUI.Controllers
{
    public class AdminFixtureController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminFixtureController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateFixtureViewModel
            {
                Teams = await GetTeamOptionsAsync(),
                Seasons = await GetSeasonOptionsAsync()
            };

            model.Fixture.WeekNumber = 1;

            return View(model);
        }
        private async Task<List<SelectListItem>> GetTeamOptionsAsync()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                "https://localhost:7145/api/Teams");

            response.EnsureSuccessStatusCode();

            var jsonData = await response.Content.ReadAsStringAsync();

            var teams =
                JsonConvert.DeserializeObject<List<ResultTeamDto>>(jsonData)
                ?? new List<ResultTeamDto>();

            return teams
                .OrderBy(team => team.TeamName)
                .Select(team => new SelectListItem
                {
                    Value = team.TeamId.ToString(),
                    Text = team.TeamName
                })
                .ToList();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateFixtureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Teams = await GetTeamOptionsAsync();
                model.Seasons = await GetSeasonOptionsAsync();
                return View(model);
            }

            var client = _httpClientFactory.CreateClient();

            var jsonData = JsonConvert.SerializeObject(model.Fixture);

            using var content = new StringContent(
                jsonData,
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                "https://localhost:7145/api/Fixtures",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    $"Maç kaydedilemedi. API yanıtı: {errorMessage}");

                model.Teams = await GetTeamOptionsAsync();
                model.Seasons = await GetSeasonOptionsAsync();

                return View(model);
            }

            TempData["SuccessMessage"] = "Maç başarıyla eklendi.";

            return RedirectToAction(nameof(Create));
        }
        private async Task<List<SelectListItem>> GetSeasonOptionsAsync()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                "https://localhost:7145/api/Seasons");

            response.EnsureSuccessStatusCode();

            var jsonData = await response.Content.ReadAsStringAsync();

            var seasons =
                JsonConvert.DeserializeObject<List<ResultSeasonDto>>(jsonData)
                ?? new List<ResultSeasonDto>();

            return seasons
                .Select(season => new SelectListItem
                {
                    Value = season.SeasonId.ToString(),
                    Text = season.SeasonName
                })
                .ToList();
        }
    }
}