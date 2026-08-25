using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using FluentValidation;

namespace Identity.Application.Queries.Roles;

public class GetRoleQueryValidator : AbstractValidator<GetRoleQuery>
{
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilter;
    private readonly IGenericRepository _repository;

    public GetRoleQueryValidator(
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
            .Must(x => !BuiltInRoles.AllRoles.Contains(x))
            .WithMessage("System define role can't be accessed.")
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
