using BazaarApi.Data;
using BazaarApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BazaarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly BazaarContext _context;
        public OrderController(BazaarContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Order>>> GetOrders()
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return Unauthorized();

            var orders = await _context.Orders
                                       .Include(o => o.OrderItems) 
                                       .Where(o => o.UserId == user.Id)
                                       .OrderByDescending(o => o.OrderDate) 
                                       .ToListAsync();

            return Ok(orders);
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<Order>> Checkout()
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return Unauthorized();

            var basket = await _context.Baskets
                                       .Include(b => b.Items)
                                       .ThenInclude(i => i.Product)
                                       .FirstOrDefaultAsync(b => b.UserId == user.Id);

            if (basket == null || basket.Items.Count == 0)
            {
                return BadRequest("Sepetiniz boş, önce ürün ekleyin.");
            }

            var order = new Order
            {
                UserId = user.Id,
                OrderDate = DateTime.UtcNow,
                TotalPrice = basket.Items.Sum(i => i.Product.Price * i.Quantity) 
            };

            foreach (var item in basket.Items)
            {
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name, 
                    Price = item.Product.Price,      
                    Quantity = item.Quantity
                };
                order.OrderItems.Add(orderItem);
            }


            _context.Orders.Add(order);


            _context.BasketItems.RemoveRange(basket.Items);

            await _context.SaveChangesAsync();

            return Ok(order);
        }

        private async Task<User> GetCurrentUserAsync()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
