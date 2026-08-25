using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.AccountsSubHeadTypes;

public class GetAccountsSubHeadTypeQueryHandler(
    ILogger<GetAccountsSubHeadTypeQueryHandler> logger,
    GetAccountsSubHeadTypeQueryValidators validator,
    IAccountSubHeadTypesRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetAccountsSubHeadTypeQuery, QueryRecordResponse<AccountSubHeadTypesResponse>>
{
    #region Fields
    private readonly ILogger<GetAccountsSubHeadTypeQueryHandler> _logger = logger;
    private readonly GetAccountsSubHeadTypeQueryValidators _validator = validator;
    private readonly IAccountSubHeadTypesRepository _repository = repository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region ctor
    #endregion

    #region Methods
    public async Task<QueryRecordResponse<AccountSubHeadTypesResponse>> Handle(
        GetAccountsSubHeadTypeQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();
            var result = await _repository.FindAsync(request.Id);
            var accountSubHeadTypesResponse = _mapper.Map<AccountSubHeadTypesResponse>(result);

            return QueryRecordResponse<AccountSubHeadTypesResponse>.BuildSuccessResponse(
                accountSubHeadTypesResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return QueryRecordResponse<AccountSubHeadTypesResponse>.BuildErrorResponse(
                ex.Message,
                _authenticationContextProvider.GetAuthenticationContext().RequestUri
            );
        }
    }
    #endregion
}
