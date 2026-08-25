using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.AccountsSubHeadTypes;

public class CreateAccountsSubHeadTypesHandler(
    ILogger<CreateAccountsSubHeadTypesHandler> logger,
    CreateAccountsSubHeadTypesValidator validator,
    IAccountSubHeadTypesRepository accountHeadTypesRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<CreateAccountsSubHeadTypesCommand, ServiceResponse>
{
    #region Fields
    private readonly ILogger<CreateAccountsSubHeadTypesHandler> _logger = logger;
    private readonly CreateAccountsSubHeadTypesValidator _validator = validator;
    private readonly IAccountSubHeadTypesRepository _accountHeadTypesRepository =
        accountHeadTypesRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;

    #endregion
    #region Ctor

    #endregion

    #region Methods
    public async Task<ServiceResponse> Handle(
        CreateAccountsSubHeadTypesCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var leaveType = _mapper.Map<Base.Domain.Entities.Accounting.AccountSubHeadTypes>(
                command
            );

            var result = await _accountHeadTypesRepository.CreateAccountSubHeadTypes(leaveType);

            var accountSubHeadTypesResponse = _mapper.Map<AccountSubHeadTypesResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                accountSubHeadTypesResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            return ServiceResponse.BuildErrorResponse(
                ex.Message,
                _authenticationContextProvider.GetAuthenticationContext().RequestUri
            );
        }
    }
    #endregion
}
