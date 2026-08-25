using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.AccountsHeadTypes;

public class CreateAccountsHeadTypesCommandHandler(
    ILogger<CreateAccountsHeadTypesCommandHandler> logger,
    CreateAccountsHeadTypesCommandValidator validator,
    IAccountHeadTypesRepository accountHeadTypesRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<CreateAccountsHeadTypesCommand, ServiceResponse>
{
    #region Fields
    private readonly ILogger<CreateAccountsHeadTypesCommandHandler> _logger = logger;
    private readonly CreateAccountsHeadTypesCommandValidator _validator = validator;
    private readonly IAccountHeadTypesRepository _accountHeadTypesRepository =
        accountHeadTypesRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;

    #endregion
    #region Ctor

    #endregion

    #region Methods
    public async Task<ServiceResponse> Handle(
        CreateAccountsHeadTypesCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var leaveType = _mapper.Map<Base.Domain.Entities.Accounting.AccountHeadTypes>(command);

            var result = await _accountHeadTypesRepository.CreateAccountHeadTypes(leaveType);

            var accountHeadTypesResponse = _mapper.Map<AccountHeadTypesResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                accountHeadTypesResponse,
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
