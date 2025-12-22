using Dapper;
using SalesSystem.Domain.Client.Repositories;
using SalesSystem.Domain.Client.ValueObjects;
using static SalesSystem.Infrastructure.Persistence.Client.ClientQueries;

namespace SalesSystem.Infrastructure.Persistence.Client;

public sealed class ClientRepository(DbSession session) : IClientRepository
{
    private readonly DbSession _session = session;

    public async Task<bool> EmailExistsAsync(string email)
    {
        var qm = ClientQueries.EmailExists(email);

        var result = await _session.Connection.ExecuteScalarAsync<int?>(
            qm.Query,
            qm.Parameters,
            _session.Transaction
        );

        return result.HasValue;
    }

    public async Task<int> AddAsync(Domain.Client.Models.Client client)
    {
        var qm = ClientQueries.Insert(
            client.Name,
            client.Email.Value,
            client.Phone
        );

        var id = await _session.Connection.ExecuteScalarAsync<int>(
            qm.Query,
            qm.Parameters,
            _session.Transaction
        );

        client.Id = id;
        return id;
    }

    public async Task UpdateAsync(Domain.Client.Models.Client client)
    {
        var qm = ClientQueries.Update(
            client.Id,
            client.Name,
            client.Email.Value,
            client.Phone
        );

        await _session.Connection.ExecuteAsync(
            qm.Query,
            qm.Parameters,
            _session.Transaction
        );
    }

    public async Task<int> RemoveAsync(int id)
    {
        var query = ClientQueries.Delete(id);

        var affectedRows = await _session.Connection.ExecuteAsync(
            query.Query,
            query.Parameters,
            _session.Transaction
        );

        return affectedRows;
    }

    public async Task<Domain.Client.Models.Client?> GetByIdAsync(int id)
    {
        var query = ClientQueries.GetById(id);

        var row = await _session.Connection.QuerySingleOrDefaultAsync<ClientRow>(
            query.Query,
            query.Parameters
        );

        if (row is null)
            return null;

        var client = Domain.Client.Models.Client.Create(
        row.Name,
        row.Email,
        row.Phone
    );

        client.Id = row.Id;  

        return client;
    }

    public async Task<IReadOnlyList<Domain.Client.Models.Client>> GetAllAsync()
    {
        var query = ClientQueries.GetAll();

        var rows = await _session.Connection.QueryAsync<ClientRow>(
            query.Query,
            query.Parameters
        );

        return [.. rows
        .Select(row =>
        {
            var client = Domain.Client.Models.Client.Create(
                row.Name,
                row.Email,
                row.Phone
            );

            client.Id = row.Id;
            return client;
        })];
    }
}
