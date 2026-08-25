using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Commands.TransactionHead;

public class UpdateTransactionHeadValidator(ITransactionHeadRepository repository)
    : AbstractValidator<UpdateTransactionHeadCommand>
{
    private readonly ITransactionHeadRepository _repository = repository;
}
