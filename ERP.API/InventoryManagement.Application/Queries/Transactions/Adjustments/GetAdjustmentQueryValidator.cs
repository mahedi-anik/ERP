using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using FluentValidation;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentQueryValidator : AbstractValidator<GetAdjustmentQuery>
{
    private readonly IGenericRepository _repository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider;

    public GetAdjustmentQueryValidator(
        IGenericRepository repository,
        IAuthenticationContextProvider authenticationContextProvider
    )
    {
        _repository = repository;
        _authenticationContextProvider = authenticationContextProvider;

        //RuleFor(x => x.Id)
        //    .Cascade(CascadeMode.Stop)
        //    .NotNull()
        //    .NotEmpty()
        //    .MustAsync(BeAnExistingAdjustment)
        //    .WithMessage($"Invalid {nameof(Adjustment)} provided.");
    }

    //private async Task<bool> BeAnExistingAdjustment(string id, CancellationToken arg)
    //{
    //    var authCtx = _authenticationContextProvider.GetAuthenticationContext();

    //    Expression<Func<Adjustment, bool>> dataFilters = x => x.Id == id;

    //    return await _repository.ExistAsync(
    //        specification: new MemberSubscriptionSpecification<Adjustment>(
    //            baseExpression: dataFilters,
    //            authContext: authCtx
    //        )
    //    );
    //}
}
