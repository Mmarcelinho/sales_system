using SalesSystem.Domain.Common.Exceptions;
using SalesSystem.Domain.Common.Interfaces;
using SalesSystem.Domain.Product.Repositories;
using SalesSystem.Domain.Sale.Repositories;

namespace SalesSystem.Application.Products.Delete;

public sealed class DeleteProductService : IDeleteProductService
{
    private readonly IProductRepository _repository;
    private readonly ISaleRepository _saleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductService(
        IProductRepository repository,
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
            throw new Exception("Produto inválido.");

        var hasSales = await _saleRepository.ExistsForProductAsync(id);
        if (hasSales)
            throw new DomainException(
                "Não é possível excluir o produto pois ele possui vendas associadas."
            );

        await _unitOfWork.BeginAsync();
        try
        {
            var affectedRows = await _repository.RemoveAsync(id);

            if (affectedRows == 0)
                throw new Exception("Produto não encontrado.");

            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
