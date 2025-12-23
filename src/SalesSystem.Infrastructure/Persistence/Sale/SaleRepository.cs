using Dapper;
using SalesSystem.Domain.Sale.Models;
using SalesSystem.Domain.Sale.Repositories;
using SalesSystem.Infrastructure.Persistence.Common;

namespace SalesSystem.Infrastructure.Persistence.Sale;

public sealed class SaleRepository : ISaleRepository
{
    private readonly DbSession _session;

    public SaleRepository(DbSession session)
    {
        _session = session;
    }

    public async Task<int> AddAsync(Domain.Sale.Models.Sale sale)
    {
        var qm = SaleQueries.InsertSale(
            sale.ClientId,
            sale.CreatedAt,
            sale.Total
        );

        var saleId = await _session.Connection.ExecuteScalarAsync<int>(
            qm.Query,
            qm.Parameters,
            _session.Transaction
        );

        sale.Id = saleId;
        return saleId;
    }

    public async Task AddItemAsync(int saleId, SaleItem item)
    {
        var qm = SaleQueries.InsertItem(
            saleId,
            item.ProductId,
            item.ProductName,
            item.Quantity,
            item.UnitPrice,
            item.Total
        );

        await _session.Connection.ExecuteAsync(
            qm.Query,
            qm.Parameters,
            _session.Transaction
        );
    }

    public async Task<bool> ExistsForClientAsync(int clientId)
    {
        var query = SaleQueries.ExistsForClient(clientId);

        var result = await _session.Connection.ExecuteScalarAsync<int?>(
            query.Query,
            query.Parameters
        );

        return result.HasValue;
    }

    public async Task<bool> ExistsForProductAsync(int productId)
    {
        var query = SaleQueries.ExistsForProduct(productId);

        var result = await _session.Connection.ExecuteScalarAsync<int?>(
            query.Query,
            query.Parameters
        );

        return result.HasValue;
    }
}
