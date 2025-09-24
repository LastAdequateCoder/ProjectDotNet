using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProductService.Models;
using ProductService.Data;
using System.Linq;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        public ProductsController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get() => await _dbContext.Products.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get(int id)
        {
            var product = await _dbContext.Products.FindAsync(id);
            if (product == null) return NotFound();
            return product;
        }

        [HttpPost]
        public async Task<ActionResult<Product>> Post(Product product)
        {
            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Product updated)
        {
            var product = await _dbContext.Products.FindAsync(id);
            if (product == null) return NotFound();
            product.Name = updated.Name;
            product.Price = updated.Price;
            product.Amount = updated.Amount;
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _dbContext.Products.FindAsync(id);
            if (product == null) return NotFound();
            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/decrease")]
        public async Task<IActionResult> DecreaseAmount(int id, [FromBody] DecreaseProductRequest request)
        {
            var product = await _dbContext.Products.FindAsync(id);
            if (product == null || product.Amount < request.Quantity)
                return BadRequest("Not enough product in stock.");
            product.Amount -= request.Quantity;
            await _dbContext.SaveChangesAsync();
            return Ok(product);
        }
    }
}
