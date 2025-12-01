using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementAssignment3.Data;
using OrderManagementAssignment3.Models;
namespace OrderManagementAssignment3.Contollers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(ApplicationDbContext context, ILogger<OrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        
        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] Order order)
        {
            var userName = User.Identity?.Name;
            order.UserName = userName;
            order.TotalAmount = order.Quantity * order.UnitPrice;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Order placed successfully", orderId = order.Id });
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var userName = User.Identity?.Name;
            var orders = await _context.Orders
                .Where(o => o.UserName == userName)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var userName = User.Identity?.Name;
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserName == userName);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Order input)
        {
            var userName = User.Identity?.Name;
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserName == userName);
            if (order == null) return NotFound();

            order.ProductName = input.ProductName;
            order.Quantity = input.Quantity;
            order.UnitPrice = input.UnitPrice;
            order.TotalAmount = input.Quantity * input.UnitPrice;

            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return Ok(order);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userName = User.Identity?.Name;

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.UserName == userName);

            if (order == null)
                return NotFound(new { message = $"Order with id {id} not found" });

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Order deleted successfully",
                deletedOrderId = id
            });
        }

    }
}
