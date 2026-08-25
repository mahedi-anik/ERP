using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Shared.Constants;
using FluentValidation;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Helpers.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositQueryHandler(
    ILogger<GetDepositQueryHandler> logger,
    IValidator<GetDepositQuery> validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper,
    IPaymentTransactionHelper paymentTransactionHelper
) : IRequestHandler<GetDepositQuery, QueryRecordResponse<DepositResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<DepositResponse>> Handle(
        GetDepositQuery request,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        // Include Organization Payment Rules.
        Func<IQueryable<Deposit>, IIncludableQueryable<Deposit, object>> includes = query =>
            query.Include(r => r.Items).ThenInclude(i => i.Account).ThenInclude(i => i.Member);

        var result = await genericRepository.FindAsync(id: request.Id, includes: includes);

        var response = mapper.Map<DepositResponse>(result); // automapper is used because of MemberName => Member.Name

        var paymentTransactions = await paymentTransactionHelper.GetPaymentTransactions(
            depositId: request.Id
        );

        foreach (var depositItem in response.Items)
        {
            depositItem.DepositItemDetails =
            [
                .. paymentTransactions
                    .Where(x => x.ItemId == depositItem.Id)
                    .GroupBy(f => new { f.ItemId, f.PaymentScheduleId })
                    .Select(x =>
                    {
                        var depositItemDetail = new DepositItemDetailResponse()
                        {
                            DepositId = depositItem.DepositId,
                            DepositItemId = depositItem.Id,
                            PaymentScheduleId = x.Key.PaymentScheduleId,
                            PaymentSchedule = mapper.Map<PaymentScheduleResponse>(
                                x.Select(y => y.PaymentSchedule).First()
                            ),
                            Amount = x.Where(t =>
                                    t.TransactionHeadId
                                    == SeedDataConstants.TransactionHeadId_CustomerFundDeposit
                                )
                                .Sum(t => t.Amount),
                            PenaltyAmount = x.Where(t =>
                                    t.TransactionHeadId
                                    == SeedDataConstants.TransactionHeadId_CustomerLateFee
                                )
                                .Sum(t => t.Amount),
                        };
                        return depositItemDetail;
                    })
                    .OrderBy(x => x.PaymentSchedule.PaymentMonth),
            ];
        }

        return Response
            .BuildQueryRecordResponse<DepositResponse>()
            .BuildSuccessResponse(result: response, requestUri: authCtx.RequestUri);
    }

    #endregion
}
