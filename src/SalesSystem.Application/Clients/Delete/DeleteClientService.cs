using SalesSystem.Application.Common.Exceptions;
using SalesSystem.Domain.Client.Repositories;
using SalesSystem.Domain.Common.Exceptions;
using SalesSystem.Domain.Common.Interfaces;
using SalesSystem.Domain.Sale.Repositories;
namespace SalesSystem.Application.Clients.Delete;

public sealed class DeleteClientService : IDeleteClientService
{
    private readonly IClientRepository _repository;
    private readonly ISaleRepository _saleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteClientService(
        IClientRepository repository,
        ISaleRepository saleRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _saleRepository = saleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(int id)
    {
        if (id <= 0)
            throw new Exception("Cliente inválido.");

        var hasSales = await _saleRepository.ExistsForClientAsync(id);
        if (hasSales)
            throw new DomainException(
                "Não é possível excluir o cliente pois ele possui vendas associadas."
            );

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
