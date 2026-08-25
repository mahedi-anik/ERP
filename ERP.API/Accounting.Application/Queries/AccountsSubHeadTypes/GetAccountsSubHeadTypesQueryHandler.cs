using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.AccountsSubHeadTypes;

public class GetAccountsSubHeadTypesQueryHandler(
    ILogger<GetAccountsSubHeadTypesQueryHandler> logger,
    GetAccountsSubHeadTypesQueryValidators validator,
    IAccountSubHeadTypesRepository accountSubHeadTypesRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetAccountsSubHeadTypesQuery, QueryRecordsResponse<AccountSubHeadTypesResponse>>
{
    #region Fields
    private readonly ILogger<GetAccountsSubHeadTypesQueryHandler> _logger = logger;
    private readonly GetAccountsSubHeadTypesQueryValidators _validator = validator;
    private readonly IAccountSubHeadTypesRepository _accountSubHeadTypesRepository =
        accountSubHeadTypesRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region ctor
    #endregion

    #region Methods
    public async Task<QueryRecordsResponse<AccountSubHeadTypesResponse>> Handle(
        GetAccountsSubHeadTypesQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();
            var result = await _accountSubHeadTypesRepository.GetAccountSubHeadTypes(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var accountSubHeadTypesResponse = _mapper.Map<AccountSubHeadTypesResponse[]>(
                result.accountSubHeadTypes
            );

            return QueryRecordsResponse<AccountSubHeadTypesResponse>.BuildSuccessResponse(
                count: result.Count,
                records: accountSubHeadTypesResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<AccountSubHeadTypesResponse>.BuildErrorResponse(
                _authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
