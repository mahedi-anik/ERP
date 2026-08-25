using FluentValidation;

namespace Identity.Application.Queries.WorkFlows;

public class GetWorkFlowsQueryValidator : AbstractValidator<GetWorkFlowsQuery>
{
    public GetWorkFlowsQueryValidator() { }
}
