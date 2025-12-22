using SalesSystem.Domain.Product.Models;
using SalesSystem.Domain.Product.Repositories;

namespace SalesSystem.Application.Products.List;

public sealed class ListProductsService : IListProductsService
{
    private readonly IProductRepository _repository;

    public ListProductsService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<Product>> ExecuteAsync()
    {
        return await _repository.GetAllAsync();
    }
}
