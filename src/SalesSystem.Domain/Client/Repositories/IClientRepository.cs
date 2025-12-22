namespace SalesSystem.Domain.Client.Repositories;

public interface IClientRepository
{
    Task<bool> EmailExistsAsync(string email);

    Task<Client.Models.Client?> GetByIdAsync(int id);

    Task<IReadOnlyList<Client.Models.Client>> GetAllAsync();

    Task<int> AddAsync(Client.Models.Client client);

    Task UpdateAsync(Client.Models.Client client);
    Task RemoveAsync(int id);
}
