using SalesSystem.Application.Common.Validation;
using SalesSystem.Domain.Common.Interfaces;
using SalesSystem.Domain.Product.Repositories;
using SalesSystem.Domain.Sale.Models;
using SalesSystem.Domain.Sale.Repositories;

namespace SalesSystem.Application.Sales.Create;

public sealed class CreateSaleService : ICreateSaleService
{
    private readonly IProductRepository _productRepository;
    private readonly ISaleRepository _saleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateSaleValidator _validator;

    public CreateSaleService(
        IProductRepository productRepository,
        ISaleRepository saleRepository,
        IUnitOfWork unitOfWork,
        CreateSaleValidator validator)
    {
        _productRepository = productRepository;
        _saleRepository = saleRepository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<int> ExecuteAsync(CreateSaleCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var productIds = command.Items.Select(i => i.ProductId).Distinct().ToArray();
        var products = await _productRepository.GetByIdsAsync(productIds);

        if (products.Count != productIds.Length)
            throw new Exception("Produto inválido.");

        var sale = Sale.Create(command.ClientId);

        foreach (var input in command.Items)
        {
            var product = products.First(p => p.Id == input.ProductId);

            product.DecreaseStock(input.Quantity);

            sale.AddItem(SaleItem.Create(
                product.Id,
                product.Name,
                input.Quantity,
                product.Price));
        }

        sale.EnsureHasItems();

        await _unitOfWork.BeginAsync();
        try
        {
            var saleId = await _saleRepository.AddAsync(sale);

            foreach (var item in sale.Items)
            {
                await _saleRepository.AddItemAsync(saleId, item);
                await _productRepository.UpdateAsync(
                    products.First(p => p.Id == item.ProductId));
            }

            await _unitOfWork.CommitAsync();
            return saleId;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
