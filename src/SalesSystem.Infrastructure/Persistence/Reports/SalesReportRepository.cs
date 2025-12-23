using System.Data;
using Dapper;
using SalesSystem.Application.Reports;

namespace SalesSystem.Infrastructure.Persistence.Reports;

public sealed class SalesReportRepository : ISalesReportRepository
{
    private readonly DbSession _session;

    public SalesReportRepository(DbSession session)
    {
        _session = session;
    }

    public async Task<DataTable> GetSalesByPeriodAsync(
        DateTime start,
        DateTime end)
    {
        var query = SalesReportQueries.ByPeriod(start, end);

        using var reader = await _session.Connection.ExecuteReaderAsync(
            query.Query,
            query.Parameters,
            _session.Transaction);

        var table = new DataTable();
        table.Load(reader);

        return table;
    }
}
