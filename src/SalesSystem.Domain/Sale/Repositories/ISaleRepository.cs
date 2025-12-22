namespace SalesSystem.Domain.Sale.Repositories;

public interface ISaleRepository
{
    Task<int> AddAsync(Sale.Models.Sale sale);

    Task AddItemAsync(int saleId, Sale.Models.SaleItem item);
}
