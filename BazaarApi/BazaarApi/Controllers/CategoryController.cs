using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BazaarApi.Data;
using BazaarApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BazaarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly BazaarContext _context;

        public CategoryController(BazaarContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Category>>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        [HttpPost]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<Category>> AddCategory(string name)
        {
            var category= new Category { Name = name };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(category);
        }
    }
}
