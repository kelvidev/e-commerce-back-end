using EcommerceApi.Data;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Category> AddCategoryAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<Product> AddProductAsync(Product product)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == product.CategoryId);

            if (!categoryExists)
                throw new ArgumentException("Category does not exist.");

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> UpdateStockAsync(int productId, int amount)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return null;

            if (product.StockQuantity + amount < 0)
                throw new InvalidOperationException("Resulting stock cannot be negative.");

            product.StockQuantity += amount;
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> UpdateProductAsync(int id, Product updated)
{
    var product = await _context.Products.FindAsync(id);
    if (product == null) return null;

    // validação de categoria (se permitir trocar)
    var categoryExists = await _context.Categories.AnyAsync(c => c.Id == updated.CategoryId);
    if (!categoryExists) throw new ArgumentException("Category does not exist.");

    product.Name = updated.Name;
    product.Description = updated.Description;
    product.Price = updated.Price;
    product.StockQuantity = updated.StockQuantity;
    product.ImageUrl = updated.ImageUrl;
    product.CategoryId = updated.CategoryId;

    await _context.SaveChangesAsync();
    return product;
}

        public async Task<IEnumerable<Category>> GetCategoriesWithProductsAsync()
        {
            return await _context.Categories
                .Include(c => c.Products)   // 👈 loads products for each category
                .AsNoTracking()             // 👈 better performance for read-only
                .ToListAsync();
        }
    }
}
