using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.AccountsSubHeadTypes;

public class UpdateAccountsSubHeadTypeHandler(
    ILogger<UpdateAccountsSubHeadTypeHandler> logger,
    UpdateAccountSubHeadTypeValidator validator,
    IAccountSubHeadTypesRepository accountSubHeadTypesRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateAccountsSubHeadTypeCommand, ServiceResponse>
{
    #region Fields
    private readonly ILogger<UpdateAccountsSubHeadTypeHandler> _logger = logger;
    private readonly UpdateAccountSubHeadTypeValidator _validator = validator;
    private readonly IAccountSubHeadTypesRepository _accountSubHeadTypesRepository =
        accountSubHeadTypesRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region Ctor
    #endregion


    #region Methods
    public async Task<ServiceResponse> Handle(
        UpdateAccountsSubHeadTypeCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var AccountSubHeadTypes =
                _mapper.Map<Base.Domain.Entities.Accounting.AccountSubHeadTypes>(command);

            var result = await _accountSubHeadTypesRepository.UpdateAccountSubHeadTypes(
                AccountSubHeadTypes
            );
            var accountSubHeadTypesResponse = _mapper.Map<AccountSubHeadTypesResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                accountSubHeadTypesResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
    #endregion
}
