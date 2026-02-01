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
    public class BasketController : ControllerBase
    {
        private readonly BazaarContext _context;
        public BasketController(BazaarContext context)
        {
            _context= context;
        }
        [HttpGet]
        public async Task<ActionResult<Basket>> GetBasket()
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return Unauthorized();

            var basket = await _context.Baskets.Include(b => b.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(b => b.UserId == user.Id);
            if (basket == null)
            {
                basket = new Basket { UserId = user.Id };
                _context.Baskets.Add(basket);
                await _context.SaveChangesAsync();
            }
            return Ok(basket);
        }

        [HttpPost("add-item")]
        public async Task<ActionResult<Basket>> AddItemToBasket(int productId, int quantity)
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return Unauthorized();

            var basket = await _context.Baskets.Include(b => b.Items).FirstOrDefaultAsync(b => b.UserId == user.Id);

            if (basket == null)
            {
                basket = new Basket { UserId = user.Id };
                _context.Baskets.Add(basket);
            }
            var existingItem=basket.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null) { existingItem.Quantity++; }
            else
            {
                basket.Items.Add(new BasketItem
                {
                    ProductId = productId,
                    Quantity = quantity
                });
            }
            await _context.SaveChangesAsync();
            return Ok(basket);
        }
        private async Task<User> GetCurrentUserAsync()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
