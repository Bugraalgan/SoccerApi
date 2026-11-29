using Microsoft.AspNetCore.Mvc;
using Project5ApiSoccer.WebUI.Models;
using System.Diagnostics;
using Newtonsoft.Json;
using Project5ApiSoccer.WebUI.Dtos.FixtureDtos;

namespace Project5ApiSoccer.WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(
            ILogger<HomeController> logger,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index(int weekNumber = 1)
        {
            if (weekNumber < 1 || weekNumber > 38)
            {
                return BadRequest("Hafta 1 ile 38 arasýnda olmalýdýr.");
            }

            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(
                $"https://localhost:7145/api/Fixtures?weekNumber={weekNumber}&status=2");

            response.EnsureSuccessStatusCode();

            var jsonData = await response.Content.ReadAsStringAsync();

            var fixtures =
                JsonConvert.DeserializeObject<List<ResultFixtureDto>>(jsonData)
                ?? new List<ResultFixtureDto>();

            ViewData["SelectedWeek"] = weekNumber;

            return View(fixtures);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
