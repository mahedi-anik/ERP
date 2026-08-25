using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using FluentValidation;
using InventoryManagement.Application.DTOs.Response;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositsByMemberQueryHandler(
    ILogger<GetDepositsByMemberQueryHandler> logger,
    IValidator<GetDepositsByMemberQuery> validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository repository
) : IRequestHandler<GetDepositsByMemberQuery, QueryRecordsResponse<DepositResponse>>
{
    #region Methods

    public async Task<QueryRecordsResponse<DepositResponse>> Handle(
        GetDepositsByMemberQuery request,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var dbContext = repository.GetDbContext();

        var deposits = await dbContext
            .DepositItems.Join(
                dbContext.Deposits,
                x => x.DepositId,
                y => y.Id,
                (x, y) => new { Deposit = y, DepositItem = x }
            )
            .Where(x => x.DepositItem.Account.Member.Id == request.MemberId)
            .ToListAsync(cancellationToken: cancellationToken);

        var feesItemResponse = ClassExtensions.MapList<DepositResponse>(deposits);

        return new QueryRecordsResponse<DepositResponse>().BuildSuccessResponse(
            count: deposits.Count,
            records: [.. feesItemResponse],
            authCtx.RequestUri
        );
    }

    #endregion
}
