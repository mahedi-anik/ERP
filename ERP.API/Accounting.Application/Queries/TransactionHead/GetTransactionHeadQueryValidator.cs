using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.TransactionHead;

public class GetTransactionHeadQueryValidator(ITransactionHeadRepository transactionHeadRepository)
    : AbstractValidator<GetTransactionHeadQuery>
{
    private readonly ITransactionHeadRepository _transactionHeadRepository =
        transactionHeadRepository;
}
