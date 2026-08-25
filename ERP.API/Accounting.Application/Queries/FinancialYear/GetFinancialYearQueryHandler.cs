using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.FinancialYear;

public class GetFinancialYearQueryHandler(
    ILogger<GetFinancialYearQueryHandler> logger,
    GetFinancialYearQueryValidator validator,
    IFinancialYearRepository financialYearRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetFinancialYearQuery, QueryRecordResponse<FinancialYearResponse>>
{
    #region Fields
    private readonly ILogger<GetFinancialYearQueryHandler> _logger = logger;
    private readonly GetFinancialYearQueryValidator _validator = validator;
    private readonly IFinancialYearRepository _financialYearRepository = financialYearRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region ctor
    #endregion

    #region Methods
    public async Task<QueryRecordResponse<FinancialYearResponse>> Handle(
        GetFinancialYearQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();
            var result = await _financialYearRepository.FindAsync(request.Id);
            var financialYearResponse = _mapper.Map<FinancialYearResponse>(result);

            return QueryRecordResponse<FinancialYearResponse>.BuildSuccessResponse(
                financialYearResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return QueryRecordResponse<FinancialYearResponse>.BuildErrorResponse(
                _authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
