using FluentValidation;

namespace Identity.Application.Queries.WorkFlowTransactions;

public class GetWorkFlowTransactionForUserQueryValidator
    : AbstractValidator<GetWorkFlowTransactionForUserQuery>
{
    public GetWorkFlowTransactionForUserQueryValidator() { }
}
