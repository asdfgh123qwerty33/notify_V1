using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using notify_V1.Models;

namespace notify_V1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TryGetController : ControllerBase
    {
        private readonly NotifyContext _context;

        public TryGetController(NotifyContext context)
        {
            _context = context;
        }

        [HttpGet("orders/{userId}")]
        public async Task<IActionResult> GetOrdersByUserId(string userId)
        {
            var orders = await _context.Orders
                .Where(n => n.UserId == userId)
                .ToListAsync();
            if (orders == null || orders.Count == 0)
            {
                return NotFound(new { Message = "No orders found for the specified user." });
            }
            return Ok(orders);
        }
    }
}
