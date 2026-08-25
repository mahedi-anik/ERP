using FluentValidation;

namespace Identity.Application.Queries.WorkFlows;

public class GetWorkFlowStatusesQueryValidator : AbstractValidator<GetWorkFlowStatusesQuery>
{
    public GetWorkFlowStatusesQueryValidator() { }
}
