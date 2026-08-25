using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using FluentValidation;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Helpers.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentQueryHandler(
    ILogger<GetAdjustmentQueryHandler> logger,
    IValidator<GetAdjustmentQuery> validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper,
    IPaymentTransactionHelper paymentTransactionHelper
) : IRequestHandler<GetAdjustmentQuery, QueryRecordResponse<AdjustmentResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<AdjustmentResponse>> Handle(
        GetAdjustmentQuery request,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        // Include Organization Payment Rules.
        Func<IQueryable<Adjustment>, IIncludableQueryable<Adjustment, object>> includes = query =>
            query.Include(r => r.Items).ThenInclude(i => i.Account).ThenInclude(i => i.Member);

        var result = await genericRepository.FindAsync(id: request.Id, includes: includes);

        var response = mapper.Map<AdjustmentResponse>(result); // used because of MemberName => Member.Name

        var paymentTransactions = await paymentTransactionHelper.GetPaymentTransactions(
            depositId: request.Id
        );

        foreach (var adjustmentItem in response.Items)
        {
            adjustmentItem.AdjustmentItemDetails =
            [
                .. paymentTransactions
                    .Where(x => x.ItemId == adjustmentItem.Id)
                    .Select(x =>
                    {
                        var adjustmentItemDetail = new AdjustmentItemDetailResponse()
                        {
                            AdjustmentId = adjustmentItem.AdjustmentId,
                            AdjustmentItemId = adjustmentItem.Id,
                            //PaymentScheduleId = x.Key.PaymentScheduleId,
                            Amount = x.Amount,
                        };
                        return adjustmentItemDetail;
                    }),
            ];
        }

        return Response
            .BuildQueryRecordResponse<AdjustmentResponse>()
            .BuildSuccessResponse(result: response, requestUri: authCtx.RequestUri);
    }

    #endregion
}
