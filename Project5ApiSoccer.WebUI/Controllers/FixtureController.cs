using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Project5ApiSoccer.WebUI.Dtos.FixtureDtos;
using Project5ApiSoccer.WebUI.Dtos.MatchEventDtos;
using Project5ApiSoccer.WebUI.Dtos.MatchStatisticDtos;
using Project5ApiSoccer.WebUI.Models;
using System.Net;

namespace Project5ApiSoccer.WebUI.Controllers
{
    public class FixtureController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public FixtureController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Detail(int id)
        {
            var client = _httpClientFactory.CreateClient();


            var fixtureResponse = await client.GetAsync(
                $"https://localhost:7145/api/Fixtures/{id}");

            if (fixtureResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound("Maç bulunamadı.");
            }

            fixtureResponse.EnsureSuccessStatusCode();

            var fixtureJson =
                await fixtureResponse.Content.ReadAsStringAsync();

            var fixture =
                JsonConvert.DeserializeObject<ResultFixtureDto>(fixtureJson);

            if (fixture == null)
            {
                return NotFound("Maç bilgisi alınamadı.");
            }


            var eventsResponse = await client.GetAsync(
                $"https://localhost:7145/api/MatchEvents/ByFixture/{id}");

            eventsResponse.EnsureSuccessStatusCode();

            var eventsJson =
                await eventsResponse.Content.ReadAsStringAsync();

            var events =
                JsonConvert.DeserializeObject<List<ResultMatchEventDto>>(
                    eventsJson)
                ?? new List<ResultMatchEventDto>();


            var statisticsResponse = await client.GetAsync(
                $"https://localhost:7145/api/MatchStatistics/ByFixture/{id}");

            statisticsResponse.EnsureSuccessStatusCode();

            ResultMatchStatisticDto? statistics = null;

            if (statisticsResponse.StatusCode != HttpStatusCode.NoContent)
            {
                var statisticsJson =
                    await statisticsResponse.Content.ReadAsStringAsync();

                statistics =
                    JsonConvert.DeserializeObject<ResultMatchStatisticDto>(
                        statisticsJson);
            }


            var model = new FixtureDetailViewModel
            {
                Fixture = fixture,
                Events = events,
                Statistics = statistics
            };

            return View(model);
        }

        public async Task<IActionResult> Index(int weekNumber = 1)
        {
            if (weekNumber < 1 || weekNumber > 38)
            {
                return BadRequest("Hafta 1 ile 38 arasında olmalıdır.");
            }

            var model = new FixtureListViewModel
            {
                SelectedWeek = weekNumber,
                NextWeek = weekNumber < 38 ? weekNumber + 1 : (int?)null
            };

            if (!model.NextWeek.HasValue)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
     $"https://localhost:7145/api/Fixtures?seasonId=2&weekNumber={model.NextWeek.Value}");

            response.EnsureSuccessStatusCode();

            var jsonData = await response.Content.ReadAsStringAsync();

            model.Fixtures =
                JsonConvert.DeserializeObject<List<ResultFixtureDto>>(jsonData)
                ?? new List<ResultFixtureDto>();

            return View(model);
        }
    }
}