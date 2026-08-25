using Accounting.Application.Repositories.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.AccountsHeadTypes;

public class DeleteAccountsHeadTypeCommandHandler(
    ILogger<DeleteAccountsHeadTypeCommandHandler> logger,
    DeleteAccountsHeadTypeCommandValidator validator,
    IAccountHeadTypesRepository accountHeadTypesRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<DeleteAccountsHeadTypeCommand, ServiceResponse>
{
    private readonly ILogger<DeleteAccountsHeadTypeCommandHandler> _logger = logger;
    private readonly DeleteAccountsHeadTypeCommandValidator _validator = validator;
    private readonly IAccountHeadTypesRepository _accountHeadTypesRepository = accountHeadTypesRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContextProvider;

    public async Task<ServiceResponse> Handle(
        DeleteAccountsHeadTypeCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var result = await _accountHeadTypesRepository.DeleteAccountHeadTypes(command.Id);

            if (result)
            {
                return ServiceResponse.BuildSuccessResponse(
                    "Account Head Type soft deleted successfully",
                    authCtx.RequestUri
                );
            }

            return ServiceResponse.BuildErrorResponse("Account Head Type not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
}
