using Microsoft.AspNetCore.Mvc;
using Project5ApiSoccer.WebApi.Context;
using Project5ApiSoccer.WebApi.Entities;

namespace Project5ApiSoccer.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustormersController : ControllerBase
    {
        private readonly ApiContext _context;

        public CustormersController(ApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult CustomerList()
        {
            var customers = _context.Customers.ToList();
            return Ok(customers);
        }
        [HttpPost]
        public IActionResult CreateCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
            return Ok("Başarıyla Eklendi");
        }

        [HttpDelete]
        public IActionResult DeleteCustomer(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null)
            {
                return NotFound();
            }
            _context.Customers.Remove(customer);
            _context.SaveChanges();
            return Ok("Başarıyla Silindi");
        }

        [HttpPut]
        public IActionResult UpdateCustomer(Customer customer)
        {
            _context.Customers.Update(customer);
            _context.SaveChanges();
            return Ok("Başarıyla Güncellendi");
        }

        [HttpGet("GetCustomer")]
        public IActionResult GetCustomerById(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }
    }
}
