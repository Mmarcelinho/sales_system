using SalesSystem.Application.Common.Validation;
using SalesSystem.Domain.Client.Repositories;
using SalesSystem.Domain.Common.Interfaces;

namespace SalesSystem.Application.Clients.Update;

public sealed class UpdateClientService : IUpdateClientService
{
    private readonly IClientRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UpdateClientValidator _validator;

    public UpdateClientService(
        IClientRepository repository,
        IUnitOfWork unitOfWork,
        UpdateClientValidator validator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task ExecuteAsync(UpdateClientCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var client = await _repository.GetByIdAsync(command.Id)
            ?? throw new Exception("Cliente não encontrado.");

        client.Update(command.Name, command.Email, command.Phone);

        await _unitOfWork.BeginAsync();
        try
        {
            await _repository.UpdateAsync(client);
            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
