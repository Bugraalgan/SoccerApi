using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Project5ApiSoccer.WebUI.Dtos.StandingDtos;

namespace Project5ApiSoccer.WebUI.Controllers
{
    public class StandingController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public StandingController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                "https://localhost:7145/api/Standings");

            response.EnsureSuccessStatusCode();

            var jsonData = await response.Content.ReadAsStringAsync();

            var standings =
                JsonConvert.DeserializeObject<List<ResultStandingDto>>(jsonData)
                ?? new List<ResultStandingDto>();

            return View(standings);
        }
    }
}