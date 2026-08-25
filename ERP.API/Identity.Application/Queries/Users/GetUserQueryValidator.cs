using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Queries.Users;

public class GetUserQueryValidator : AbstractValidator<GetUserQuery>
{
    private readonly IGenericRepository _repository;
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilter;

    public GetUserQueryValidator(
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
        Expression<Func<AppUser, bool>> dataFilters = x => x.Id == userId;

        dataFilters = await _organizationalContextDataFilter.AddOrganizationalContextDataFilter(
            dataFilters: dataFilters
        );

        return await _repository.ExistAsync(dataFilters);
    }
}
