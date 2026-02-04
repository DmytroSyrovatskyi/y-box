using y_box.Domain.Entities;

namespace y_box.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product> GetAsync(int id);
        Task<List<Product>> GetProductsByIdsAsync(List<int> ids);
        Task<List<Product>> GetSortedProductsAsync(string category, Dictionary<string, List<string>> filters);
        Task<Product> UpdateProductAsync(Product product);
        Task<Product> DeleteProductAsync (Product product);
        Task<int> AddProductAsync(Product product);
    }
}