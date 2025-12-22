using SalesSystem.Application.Common.Validation;
using SalesSystem.Domain.Common.Interfaces;
using SalesSystem.Domain.Product.Models;
using SalesSystem.Domain.Product.Repositories;

namespace SalesSystem.Application.Products.Create;

public sealed class CreateProductService : ICreateProductService
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateProductValidator _validator;

    public CreateProductService(
        IProductRepository repository,
        IUnitOfWork unitOfWork,
        CreateProductValidator validator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<int> ExecuteAsync(CreateProductCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var product = Product.Create(
            command.Name,
            command.Description,
            command.Price,
            command.Stock
        );

        await _unitOfWork.BeginAsync();
        try
        {
            var id = await _repository.AddAsync(product);
            await _unitOfWork.CommitAsync();
            return id;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
