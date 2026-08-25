using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.AccountsSubHeadTypes;

public class GetAccountSubHeadTypesByAccountsHeadQueryHandler(
    ILogger<GetAccountSubHeadTypesByAccountsHeadQueryHandler> logger,
    GetAccountSubHeadTypesByAccountsHeadQueryValidator validator,
    IAccountSubHeadTypesRepository accountSubHeadTypesRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
)
    : IRequestHandler<
        GetAccountSubHeadTypesByAccountsHeadQuery,
        QueryRecordsResponse<AccountSubHeadTypesResponse>
    >
{
    #region Fields
    private readonly ILogger<GetAccountSubHeadTypesByAccountsHeadQueryHandler> _logger = logger;
    private readonly GetAccountSubHeadTypesByAccountsHeadQueryValidator _validator = validator;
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
        GetAccountSubHeadTypesByAccountsHeadQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();
            var result = await _accountSubHeadTypesRepository.GetAccountSubHeadTypesByAccountsHead(
                accountHeadTypeId: request.AccountHeadTypeId
            );

            var count = result.Count;
            var accountSubHeadTypesResponse = _mapper.Map<AccountSubHeadTypesResponse[]>(
                result.accountSubHeadTypes
            );

            return QueryRecordsResponse<AccountSubHeadTypesResponse>.BuildSuccessResponse(
                count: count,
                records: accountSubHeadTypesResponse,
                requestUri: authCtx.RequestUri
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
