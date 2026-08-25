using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.AccountsHeadTypes;

public class GetAccountsHeadTypesHandler(
    ILogger<GetAccountsHeadTypesHandler> logger,
    GetAccountsHeadTypesValidators validator,
    IAccountHeadTypesRepository accountHeadTypesRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetAccountsHeadTypesQuery, QueryRecordsResponse<AccountHeadTypesResponse>>
{
    #region Fields
    private readonly ILogger<GetAccountsHeadTypesHandler> _logger = logger;
    private readonly GetAccountsHeadTypesValidators _validator = validator;
    private readonly IAccountHeadTypesRepository _accountHeadTypesRepository =
        accountHeadTypesRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region ctor
    #endregion

    #region Methods
    public async Task<QueryRecordsResponse<AccountHeadTypesResponse>> Handle(
        GetAccountsHeadTypesQuery request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var result = await _accountHeadTypesRepository.GetAccountHeadTypes(
            searchTerm: request.SearchTerm,
            pageIndex: request.PageIndex,
            pageSize: request.PageSize
        );

        var accountHeadTypesResponse = _mapper.Map<AccountHeadTypesResponse[]>(
            result.accountHeadTypes
        );

        return QueryRecordsResponse<AccountHeadTypesResponse>.BuildSuccessResponse(
            count: result.Count,
            records: accountHeadTypesResponse,
            authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{

        //    _logger.LogError(ex, ex.Message);
        //    return Response.BuildQueryRecordsResponse<AccountHeadTypesResponse>().BuildErrorResponse(Response.BuildErrorResponse().BuildExternalError(ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri));

        //}
    }
    #endregion
}
