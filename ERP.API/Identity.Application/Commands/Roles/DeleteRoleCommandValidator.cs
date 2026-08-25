using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using FluentValidation;

namespace Identity.Application.Commands.Roles;

public class DeleteRoleCommandValidator : AbstractValidator<DeleteRoleCommand>
{
    private readonly IGenericRepository _genericRepository;
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilterService;

    public DeleteRoleCommandValidator(
        IGenericRepository genericRepository,
        IOrganizationalContextDataFilterService organizationalContextDataFilterService
    )
    {
        _genericRepository = genericRepository;
        _organizationalContextDataFilterService = organizationalContextDataFilterService;

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .Must(x => !BuiltInRoles.AllRoles.Contains(x))
            .WithMessage("Can't delete built in roles.")
            .MustAsync(BeAnExistingRole)
            .WithMessage("Role doesn't exists.")
            .MustAsync(NotBeAssignedToUser)
            .WithMessage("This Role is assigned to users. Unassigned first.");
    }

    private async Task<bool> BeAnExistingRole(string roleId, CancellationToken arg2)
    {
        Expression<Func<AppRole, bool>> dataFilters = x => x.Id == roleId;

        dataFilters =
            await _organizationalContextDataFilterService.AddOrganizationalContextDataFilter(
                dataFilters
            );

        return await _genericRepository.ExistAsync(dataFilters);
    }

    private async Task<bool> NotBeAssignedToUser(string roleId, CancellationToken arg2)
    {
        return !await _genericRepository.ExistAsync<UserRoleMap>(x => x.RoleId == roleId);
    }
}
