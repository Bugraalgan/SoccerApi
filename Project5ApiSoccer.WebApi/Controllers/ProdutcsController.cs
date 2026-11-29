using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Context;
using Project5ApiSoccer.WebApi.Dtos;
using Project5ApiSoccer.WebApi.Entities;

namespace Project5ApiSoccer.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutcsController : ControllerBase
    {
        private readonly ApiContext _context;

        public ProdutcsController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult ProductList()
        {
            var values = _context.Products.Include(x => x.Category)
                        .Select(x => new ResultProductDto
                        {
                            ProductId = x.ProductId,
                            ProductName = x.ProductName,
                            ProductStock = x.ProductStock,
                            ProductPrice = x.ProductPrice,
                            CategoryName = x.Category.CategoryName
                        })
                        .ToList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateProduct(CreateProductDto createProductDto)
        {
            var product = new Product
            {
                ProductName = createProductDto.ProductName,
                ProductStock = createProductDto.ProductStock,
                ProductPrice = createProductDto.ProductPrice,
                CategoryId = createProductDto.CategoryId
            };
            _context.Products.Add(product);
            _context.SaveChanges();
            return Ok("Ekleme Başarılı");
        }
    }
}
