using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Validators.Interface;
using Base.Domain.Entities.Base;
using FluentValidation;

namespace Base.Application.Validators;

public class HasOrganizationalEntityPermissionValidator<TEntity>
    : AbstractValidator<IHasEntityPermission>
    where TEntity : OrganizationalEntityBase
{
    private readonly IGenericRepository _repository;
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilter;

    public HasOrganizationalEntityPermissionValidator(
        IGenericRepository repository,
        IOrganizationalContextDataFilterService organizationalContextDataFilter
    )
    {
        _repository = repository;
        _organizationalContextDataFilter = organizationalContextDataFilter;

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingUser)
            .WithMessage("User doesn't exist.");
    }

    private async Task<bool> BeAnExistingUser(string userId, CancellationToken arg2)
    {
        Expression<Func<TEntity, bool>> dataFilters = x => x.Id == userId;

        dataFilters = await _organizationalContextDataFilter.AddOrganizationalContextDataFilter(
            dataFilters: dataFilters
        );

        return await _repository.ExistAsync(dataFilters);
    }
}
