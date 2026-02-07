using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EcommerceApi.Models;
using EcommerceApi.Services;

namespace EcommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Matches "role" claim from your AuthController
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("categories")]
        public async Task<IActionResult> CreateCategory([FromBody] Category category)
        {
            var result = await _adminService.AddCategoryAsync(category);
            return Ok(result);
        }

        [HttpPost("products")]
        public async Task<IActionResult> CreateProduct([FromBody] Product product)
        {
            try
            {
                var result = await _adminService.AddProductAsync(product);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("products/{id}/update-stock")]
        public async Task<IActionResult> UpdateStock(int id, [FromQuery] int amount)
        {
            try
            {
                var product = await _adminService.UpdateStockAsync(id, amount);
                if (product == null) return NotFound("Product not found");
                return Ok(product);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product updated)
        {
            try
            {
                var result = await _adminService.UpdateProductAsync(id, updated);
                if (result == null) return NotFound("Product not found");
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("categories-with-products")]
        public async Task<IActionResult> GetCategoriesWithProducts()
        {
            // _adminService should return categories with their products
            var categories = await _adminService.GetCategoriesWithProductsAsync();
            return Ok(categories);
        }
    }
}