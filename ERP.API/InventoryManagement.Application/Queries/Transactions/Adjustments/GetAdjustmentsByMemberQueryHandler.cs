using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using FluentValidation;
using InventoryManagement.Application.DTOs.Response;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentsByMemberQueryHandler(
    ILogger<GetAdjustmentsByMemberQueryHandler> logger,
    IValidator<GetAdjustmentsByMemberQuery> validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository repository
) : IRequestHandler<GetAdjustmentsByMemberQuery, QueryRecordsResponse<AdjustmentResponse>>
{
    #region Methods

    public async Task<QueryRecordsResponse<AdjustmentResponse>> Handle(
        GetAdjustmentsByMemberQuery request,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var dbContext = repository.GetDbContext();

        var deposits = await dbContext
            .AdjustmentItems.Join(
                dbContext.Adjustments,
                x => x.AdjustmentId,
                y => y.Id,
                (x, y) => new { Adjustment = y, AdjustmentItem = x }
            )
            .Where(x => x.AdjustmentItem.Account.Member.Id == request.MemberId)
            .ToListAsync(cancellationToken: cancellationToken);

        var feesItemResponse = ClassExtensions.MapList<AdjustmentResponse>(deposits);

        return new QueryRecordsResponse<AdjustmentResponse>().BuildSuccessResponse(
            count: deposits.Count,
            records: [.. feesItemResponse],
            authCtx.RequestUri
        );
    }

    #endregion
}
