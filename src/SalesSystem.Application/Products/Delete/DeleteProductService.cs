using SalesSystem.Domain.Common.Interfaces;
using SalesSystem.Domain.Product.Repositories;

namespace SalesSystem.Application.Products.Delete;

public sealed class DeleteProductService : IDeleteProductService
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductService(
        IProductRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(int id)
    {
        if (id <= 0)
            throw new Exception("Produto inválido.");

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
