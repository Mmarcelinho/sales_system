using SalesSystem.Application.Common.Exceptions;
using SalesSystem.Domain.Client.Repositories;
using SalesSystem.Domain.Common.Interfaces;
namespace SalesSystem.Application.Clients.Delete;

public sealed class DeleteClientService : IDeleteClientService
{
    private readonly IClientRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteClientService(
        IClientRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(int id)
    {
        if (id <= 0)
            throw new Exception("Cliente inválido.");

        await _unitOfWork.BeginAsync();
        try
        {
            var affectedRows = await _repository.RemoveAsync(id);

            if (affectedRows == 0)
                throw new NotFoundException("Cliente não encontrado.");

            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
