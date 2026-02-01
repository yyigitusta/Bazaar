using BazaarApi.Data;
using BazaarApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BazaarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly BazaarContext _context;
        public ProductController(BazaarContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Product>>> GetProducts()
        {
            return await _context.Products.Include(p => p.Category).ToListAsync();

        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Product>> AddProduct([FromForm] string name, [FromForm] string description, [FromForm] decimal price, [FromForm] int categoryId, IFormFile image)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null) return BadRequest("Geçersiz Kategori ID");

            string imageUrl = string.Empty;

            if (image != null && image.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);

                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var filePath = Path.Combine(path, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                imageUrl = "/images/" + fileName;
            }

           
            var product = new Product
            {
                Name = name,
                Description = description,
                Price = price,
                CategortId = categoryId,
                ImageUrl = imageUrl 
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return Ok(product);
        }
    }
}
