using SalesSystem.Domain.Client.Models;
using SalesSystem.Domain.Client.Repositories;

namespace SalesSystem.Application.Clients.List;

public sealed class ListClientsService : IListClientsService
{
    private readonly IClientRepository _repository;

    public ListClientsService(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<Client>> ExecuteAsync()
    {
        return await _repository.GetAllAsync();
    }
}
