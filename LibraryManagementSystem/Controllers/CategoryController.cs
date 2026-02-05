using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        
        // ADD CATEGORY (ADMIN)
        
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddCategory([FromBody] Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                return BadRequest("Category name is required");

            var exists = await _context.Categories
                .AnyAsync(c => c.Name == category.Name);

            if (exists)
                return BadRequest("Category already exists");

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Ok(category);
        }

        
        // GET ALL CATEGORIES
        
        [Authorize]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _context.Categories
            .Select(c => new 
            {
                c.CategoryId,
                c.Name
            })
            .ToListAsync();
            return Ok(categories);
        }
    }
}
