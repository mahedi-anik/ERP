using Accounting.Application.Services.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.JV;

public class JVCommandHandler(
    ILogger<JVCommandHandler> logger,
    JVCommandValidators validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IAccountingTransactionGeneratorService accountingTransactionGeneratorService
) : IRequestHandler<JVCommand, ServiceResponse>
{
    #region methods

    public async Task<ServiceResponse> Handle(
        JVCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            //await accountingTransactionGeneratorService.CreateVoucherTransaction(
            //    command.TransactionResponses
            //);

            return ServiceResponse.BuildSuccessResponse(true, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(
                ex.Message,
                authenticationContextProvider.GetAuthenticationContext().RequestUri
            );
        }
    }

    #endregion
}
