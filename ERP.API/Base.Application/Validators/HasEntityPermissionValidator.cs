using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Validators.Interface;
using Base.Domain.Entities.Base;
using FluentValidation;

namespace Base.Application.Validators;

public class HasEntityPermissionValidator<TEntity> : AbstractValidator<IHasEntityPermission>
    where TEntity : EntityBase
{
    private readonly IGenericRepository _repository;

    public HasEntityPermissionValidator(IGenericRepository repository)
    {
        _repository = repository;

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

        return await _repository.ExistAsync(dataFilters);
    }
}
