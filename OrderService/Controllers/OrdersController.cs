using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OrderService.Models;
using OrderService.Services;
using OrderService.Data;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly ProductApiClient _productApiClient;
        private readonly CustomerApiClient _customerApiClient;
        private readonly RabbitMqPublisher _rabbitMqPublisher = new RabbitMqPublisher();

        public OrdersController(AppDbContext dbContext, ProductApiClient productApiClient, CustomerApiClient customerApiClient)
        {
            _dbContext = dbContext;
            _productApiClient = productApiClient;
            _customerApiClient = customerApiClient;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> Get() => await _dbContext.Orders.ToListAsync();

        [HttpGet("{id}/product")]
        public async Task<IActionResult> GetProductForOrder(int id)
        {
            var order = await _dbContext.Orders.FindAsync(id);
            if (order == null) return NotFound();
            var product = await _productApiClient.GetProductAsync(order.ProductId);
            if (product == null) return NotFound("Product not found");
            return Ok(product);
        }

        [HttpGet("{id}/customer")]
        public async Task<IActionResult> GetCustomerForOrder(int id)
        {
            var order = await _dbContext.Orders.FindAsync(id);
            if (order == null) return NotFound();
            var customer = await _customerApiClient.GetCustomerAsync(order.CustomerId);
            if (customer == null) return NotFound("Customer not found");
            return Ok(customer);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> Get(int id)
        {
            var order = await _dbContext.Orders.FindAsync(id);
            if (order == null) return NotFound();
            return order;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> Post(Order order)
        {
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Order updated)
        {
            var order = await _dbContext.Orders.FindAsync(id);
            if (order == null) return NotFound();
            order.ProductId = updated.ProductId;
            order.CustomerId = updated.CustomerId;
            order.Quantity = updated.Quantity;
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _dbContext.Orders.FindAsync(id);
            if (order == null) return NotFound();
            _dbContext.Orders.Remove(order);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("buy")]
        public async Task<IActionResult> BuyProduct([FromBody] BuyProductRequest request)
        {
            var product = await _productApiClient.GetProductAsync(request.ProductId);
            if (product == null || product.Amount < request.Quantity)
                return BadRequest("Product not available in requested quantity.");

            var success = await _productApiClient.DecreaseProductAmountAsync(request.ProductId, request.Quantity);
            if (!success)
                return StatusCode(500, "Failed to update product amount.");

            var order = new Order
            {
                ProductId = request.ProductId,
                CustomerId = request.CustomerId,
                Quantity = request.Quantity,
            };
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            var notificationMsg = $"Your order #{order.Id} for product #{order.ProductId} has been placed.";
            _rabbitMqPublisher.PublishNotification(order.CustomerId, notificationMsg);

            return Ok(order);
        }
    }
}
