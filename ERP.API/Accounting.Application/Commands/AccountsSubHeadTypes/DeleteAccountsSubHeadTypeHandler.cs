using Accounting.Application.Repositories.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.AccountsSubHeadTypes;

public class DeleteAccountsSubHeadTypeHandler(
    ILogger<DeleteAccountsSubHeadTypeHandler> logger,
    DeleteAccountsSubHeadTypeValidator validator,
    IAccountSubHeadTypesRepository accountSubHeadTypesRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<DeleteAccountsSubHeadTypeCommand, ServiceResponse>
{
    private readonly ILogger<DeleteAccountsSubHeadTypeHandler> _logger = logger;
    private readonly DeleteAccountsSubHeadTypeValidator _validator = validator;
    private readonly IAccountSubHeadTypesRepository _accountSubHeadTypesRepository = accountSubHeadTypesRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContextProvider;

    public async Task<ServiceResponse> Handle(
        DeleteAccountsSubHeadTypeCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var result = await _accountSubHeadTypesRepository.DeleteAccountSubHeadTypes(command.Id);

            if (result)
            {
                return ServiceResponse.BuildSuccessResponse(
                    "Account Sub Head Type soft deleted successfully",
                    authCtx.RequestUri
                );
            }

            return ServiceResponse.BuildErrorResponse("Account Sub Head Type not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
}
