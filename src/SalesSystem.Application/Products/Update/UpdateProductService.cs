using SalesSystem.Application.Common.Validation;
using SalesSystem.Domain.Common.Interfaces;
using SalesSystem.Domain.Product.Repositories;

namespace SalesSystem.Application.Products.Update;

public sealed class UpdateProductService : IUpdateProductService
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UpdateProductValidator _validator;

    public UpdateProductService(
        IProductRepository repository,
        IUnitOfWork unitOfWork,
        UpdateProductValidator validator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task ExecuteAsync(UpdateProductCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var product = await _repository.GetByIdAsync(command.Id)
            ?? throw new Exception("Produto não encontrado.");

        product.Update(
            command.Name,
            command.Description,
            command.Price,
            command.Stock
        );

        await _unitOfWork.BeginAsync();
        try
        {
            await _repository.UpdateAsync(product);
            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
