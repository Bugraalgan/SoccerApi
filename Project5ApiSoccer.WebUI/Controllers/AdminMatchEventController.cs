using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Project5ApiSoccer.WebUI.Dtos.FixtureDtos;
using Project5ApiSoccer.WebUI.Models;
using System.Net;
using System.Text;

namespace Project5ApiSoccer.WebUI.Controllers
{
    public class AdminMatchEventController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminMatchEventController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int fixtureId)
        {
            var model = new CreateMatchEventViewModel();
            model.Event.FixtureId = fixtureId;

            if (!await LoadFixtureAsync(model))
            {
                return NotFound("Maç bulunamadı.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMatchEventViewModel model)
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

            var jsonData = JsonConvert.SerializeObject(model.Event);

            using var content = new StringContent(
                jsonData,
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                "https://localhost:7145/api/MatchEvents",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    $"Olay kaydedilemedi. API yanıtı: {errorMessage}");

                return View(model);
            }

            TempData["SuccessMessage"] = "Maç olayı başarıyla eklendi.";

            return RedirectToAction(
                "Detail",
                "Fixture",
                new { id = model.Event.FixtureId });
        }
        private async Task<bool> LoadFixtureAsync(
            CreateMatchEventViewModel model)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                $"https://localhost:7145/api/Fixtures/{model.Event.FixtureId}");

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

            model.Teams = new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = fixture.HomeTeamId.ToString(),
                    Text = fixture.HomeTeamName
                },
                new SelectListItem
                {
                    Value = fixture.AwayTeamId.ToString(),
                    Text = fixture.AwayTeamName
                }
            };

            return true;
        }
    }
}