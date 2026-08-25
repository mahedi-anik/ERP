using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.AccountsHeadTypes;

public class GetAccountsHeadTypeHandler(
    ILogger<GetAccountsHeadTypeHandler> logger,
    GetAccountsHeadTypeValidators validator,
    IAccountHeadTypesRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetAccountsHeadTypeQuery, QueryRecordResponse<AccountHeadTypesResponse>>
{
    #region Fields
    private readonly ILogger<GetAccountsHeadTypeHandler> _logger = logger;
    private readonly GetAccountsHeadTypeValidators _validator = validator;
    private readonly IAccountHeadTypesRepository _repository = repository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region ctor
    #endregion

    #region Methods
    public async Task<QueryRecordResponse<AccountHeadTypesResponse>> Handle(
        GetAccountsHeadTypeQuery request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var result = await _repository.FindAsync(request.Id);
        var accountHeadTypesResponse = _mapper.Map<AccountHeadTypesResponse>(result);

        return QueryRecordResponse<AccountHeadTypesResponse>.BuildSuccessResponse(
            accountHeadTypesResponse,
            authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{

        //    _logger.LogError(ex, ex.Message);
        //    return Response.BuildQueryRecordResponse<AccountHeadTypesResponse>().BuildErrorResponse(
        //        Response.BuildErrorResponse().BuildExternalError(ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri));

        //}
    }
    #endregion
}
