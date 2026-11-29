using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Project5ApiSoccer.WebUI.Dtos.FixtureDtos;
using Project5ApiSoccer.WebUI.Models;
using System.Net;
using System.Text;

namespace Project5ApiSoccer.WebUI.Controllers
{
    public class AdminMatchStatisticController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminMatchStatisticController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int fixtureId)
        {
            var model = new CreateMatchStatisticViewModel();
            model.Statistic.FixtureId = fixtureId;

            if (!await LoadFixtureAsync(model))
            {
                return NotFound("Maç bulunamadı.");
            }

            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                $"https://localhost:7145/api/MatchStatistics/ByFixture/{fixtureId}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound("Maç bulunamadı.");
            }

            response.EnsureSuccessStatusCode();

            if (response.StatusCode == HttpStatusCode.OK)
            {
                TempData["InfoMessage"] =
                    "Bu maçın istatistikleri zaten eklenmiş.";

                return RedirectToAction(
                    "Detail",
                    "Fixture",
                    new { id = fixtureId });
            }

            return View(model);
        }

        private async Task<bool> LoadFixtureAsync(
            CreateMatchStatisticViewModel model)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                $"https://localhost:7145/api/Fixtures/{model.Statistic.FixtureId}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            response.EnsureSuccessStatusCode();

            var jsonData = await response.Content.ReadAsStringAsync();

            var fixture =
                JsonConvert.DeserializeObject<ResultFixtureDto>(jsonData);

            if (fixture == null)
            {
                return false;
            }

            model.MatchTitle =
                $"{fixture.HomeTeamName} - {fixture.AwayTeamName}";

            model.HomeTeamName = fixture.HomeTeamName;
            model.AwayTeamName = fixture.AwayTeamName;

            return true;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    CreateMatchStatisticViewModel model)
        {
            if (!await LoadFixtureAsync(model))
            {
                return NotFound("Maç bulunamadı.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient();

            var jsonData = JsonConvert.SerializeObject(model.Statistic);

            using var content = new StringContent(
                jsonData,
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                "https://localhost:7145/api/MatchStatistics",
                content);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu maçın istatistikleri zaten eklenmiş.");

                return View(model);
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    $"İstatistikler kaydedilemedi. API yanıtı: {errorMessage}");

                return View(model);
            }

            TempData["SuccessMessage"] =
                "Maç istatistikleri başarıyla eklendi.";

            return RedirectToAction(
                "Detail",
                "Fixture",
                new { id = model.Statistic.FixtureId });
        }
    }
}