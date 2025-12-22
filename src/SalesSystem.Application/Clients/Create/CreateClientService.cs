using SalesSystem.Application.Common.Validation;
using SalesSystem.Domain.Client.Repositories;
using SalesSystem.Domain.Common.Interfaces;

namespace SalesSystem.Application.Clients.Create;


public sealed class CreateClientService : ICreateClientService
{
    private readonly IClientRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateClientValidator _createValidator;

    public CreateClientService(
        IClientRepository repository,
        IUnitOfWork unitOfWork,
        CreateClientValidator createValidator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
    }

    public async Task<int> ExecuteAsync(CreateClientCommand command)
    {
        await _createValidator.ValidateAndThrowAsync(command);

        if (await _repository.EmailExistsAsync(command.Email))
            throw new Exception("E-mail já cadastrado.");

        var client = Domain.Client.Models.Client.Create(
            command.Name,
            command.Email,
            command.Phone
        );

        await _unitOfWork.BeginAsync();
        try
        {
            var id = await _repository.AddAsync(client);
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