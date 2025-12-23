using System.Data;

namespace SalesSystem.Application.Reports;

public sealed class SalesReportService : ISalesReportService
{
    private readonly ISalesReportRepository _repository;

    public SalesReportService(ISalesReportRepository repository)
    {
        _repository = repository;
    }

    public async Task<DataTable> GetByPeriodAsync(DateTime start, DateTime end)
    {
        var rawData = await _repository.GetSalesByPeriodAsync(start, end);

        var table = SalesReportDataTable.Create();

        foreach (DataRow row in rawData.Rows)
        {
            SalesReportDataTable.AddRow(
                table,
                (int)row["ClientId"],
                row["ClientName"].ToString()!,
                (int)row["SaleId"],
                (DateTime)row["SoldAt"],
                row["ProductName"].ToString()!,
                (int)row["Quantity"],
                (decimal)row["UnitPrice"],
                (decimal)row["LineTotal"]
            );
        }

        return table;
    }
}
