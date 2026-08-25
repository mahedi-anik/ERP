using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.FinancialYear;

public class GetFinancialYearsQueryHandler(
    ILogger<GetFinancialYearsQueryHandler> logger,
    GetFinancialYearsQueryValidator validator,
    IFinancialYearRepository financialYearRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetFinancialYearsQuery, QueryRecordsResponse<FinancialYearResponse>>
{
    #region Fields
    private readonly ILogger<GetFinancialYearsQueryHandler> _logger = logger;
    private readonly GetFinancialYearsQueryValidator _validator = validator;
    private readonly IFinancialYearRepository _financialYearRepository = financialYearRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region ctor
    #endregion

    #region Methods
    public async Task<QueryRecordsResponse<FinancialYearResponse>> Handle(
        GetFinancialYearsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();
            var result = await _financialYearRepository.GetFinancialYears(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var financialYearResponse = _mapper.Map<FinancialYearResponse[]>(result.financialYears);

            return QueryRecordsResponse<FinancialYearResponse>.BuildSuccessResponse(
                count: result.Count,
                records: financialYearResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<FinancialYearResponse>.BuildErrorResponse(
                _authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
