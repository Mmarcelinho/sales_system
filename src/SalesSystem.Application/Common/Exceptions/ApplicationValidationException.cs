using FluentValidation.Results;

namespace SalesSystem.Application.Common.Exceptions;

public sealed class ApplicationValidationException : ApplicationException
{
    public IReadOnlyList<string> Errors { get; }

    public ApplicationValidationException(IEnumerable<ValidationFailure> failures)
        : base("Erro de validação.")
    {
        Errors = failures.Select(f => f.ErrorMessage).ToList();
    }
}
