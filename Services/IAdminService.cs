using EcommerceApi.Models;

namespace EcommerceApi.Services
{
    public interface IAdminService
    {
        Task<Category> AddCategoryAsync(Category category);
        Task<Product> AddProductAsync(Product product);
        Task<Product?> UpdateStockAsync(int productId, int amount);
        Task<IEnumerable<Category>> GetCategoriesWithProductsAsync();
        Task<Product?> UpdateProductAsync(int id, Product updated);
    }
}