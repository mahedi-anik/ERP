using System.Data;
using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Accounting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.CR;

public class GetCRQueryHandler(
    ILogger<GetCRQueryHandler> logger,
    GetCRQueryValidator validator,
    ICRRepository repository,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetCRQuery, QueryRecordResponse<VoucherResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<VoucherResponse>> Handle(
        GetCRQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            //var result = await repository.GetCRTransactionsByVoucherNo(
            //    voucherType: VoucherType.CR,
            //    VoucherNo: request.VoucherNo
            //);

            // Decide whether to include FeatureRoleMaps or not
            Func<IQueryable<Voucher>, IIncludableQueryable<Voucher, object>> includes = query =>
                query
                    .Include(r => r.AccountHeadType)
                    .Include(r => r.AccountSubHeadType)
                    .Include(r => r.Items);

            var result =
                await genericRepository.FindAsync(x => x.Id == request.Id, includes: includes)
                ?? throw new DataException("Invalid voucher");

            var response = ClassExtensions.Map<VoucherResponse>(
                source: result,
                propertyMappings: new Dictionary<string, string>
                {
                    {
                        nameof(VoucherResponse.AccountHeadTypeName),
                        $"{nameof(Voucher.AccountHeadType)}.{nameof(Voucher.AccountHeadType.AccountHeadTypeName)}"
                    },
                    {
                        nameof(VoucherResponse.AccountSubHeadTypeName),
                        $"{nameof(Voucher.AccountHeadType)}.{nameof(Voucher.AccountSubHeadType.AccountSubHeadTypeName)}"
                    },
                },
                excludedProperties: [nameof(VoucherResponse.Items)]
            );

            response.Items = [];
            foreach (var voucherItem in result.Items)
            {
                response.Items.Add(new VoucherItemResponse(voucherItem));
            }

            return QueryRecordResponse<VoucherResponse>.BuildSuccessResponse(
                result: response,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);

            return QueryRecordResponse<VoucherResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
