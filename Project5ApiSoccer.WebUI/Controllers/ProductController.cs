using Microsoft.AspNetCore.Mvc;
using Project5ApiSoccer.WebUI.Dtos.ProdutcDtos;
using Newtonsoft.Json;

namespace Project5ApiSoccer.WebUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> ProductList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7145/api/Produtcs");
            var jsonData = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultProductDto>>(jsonData);

            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid)
                return View(createProductDto);

            var client = _httpClientFactory.CreateClient();

            var jsonData = System.Text.Json.JsonSerializer.Serialize(createProductDto);
            var content = new StringContent(
                jsonData,
                System.Text.Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                "https://localhost:7145/api/Produtcs",
                content);

            response.EnsureSuccessStatusCode();

            return RedirectToAction("ProductList");
        }
    }
}
