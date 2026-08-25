using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Queries.WorkFlows;

public class GetWorkFlowQueryValidator : AbstractValidator<GetWorkFlowQuery>
{
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilter;
    private readonly IGenericRepository _repository;

    public GetWorkFlowQueryValidator(
        IGenericRepository repository,
        IOrganizationalContextDataFilterService organizationalContextDataFilter
    )
    {
        _organizationalContextDataFilter = organizationalContextDataFilter;
        _repository = repository;

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingRole)
            .WithMessage("Role doesn't exist.");
    }

    private async Task<bool> BeAnExistingRole(string id, CancellationToken arg)
    {
        Expression<Func<AppRole, bool>> dataFilters = x => x.Id == id;

        dataFilters = await _organizationalContextDataFilter.AddOrganizationalContextDataFilter(
            dataFilters: dataFilters
        );

        return await _repository.ExistAsync(dataFilters);
    }
}
