using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.TransactionHead;

public class GetTransactionHeadTypesByAccountsHeadSubHeadQueryValidator(
    ITransactionHeadRepository transactionHeadRepository
) : AbstractValidator<GetTransactionHeadTypesByAccountsHeadSubHeadQuery>
{
    private readonly ITransactionHeadRepository _transactionHeadRepository =
        transactionHeadRepository;
}
