using FluentValidation;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositsByMemberValidator : AbstractValidator<GetDepositsByMemberQuery>
{
    public GetDepositsByMemberValidator() { }
}
