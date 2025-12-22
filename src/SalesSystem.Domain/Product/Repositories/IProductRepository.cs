using SalesSystem.Domain.Product.Models;

namespace SalesSystem.Domain.Product.Repositories;

public interface IProductRepository
{
    Task<Product.Models.Product?> GetByIdAsync(int id);

    Task<IReadOnlyList<Product.Models.Product>> GetAllAsync();

    Task<IReadOnlyList<Product.Models.Product>> GetByIdsAsync(IEnumerable<int> ids);
    Task<int> AddAsync(Product.Models.Product product);

    Task UpdateAsync(Product.Models.Product product);

    Task RemoveAsync(int id);
}
