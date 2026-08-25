using Accounting.Application.Repositories.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.TransactionHead;

public class DeleteTransactionHeadHandler(
    ILogger<DeleteTransactionHeadHandler> logger,
    DeleteTransactionHeadValidator validator,
    ITransactionHeadRepository transactionHeadRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<DeleteTransactionHeadCommand, ServiceResponse>
{
    private readonly ILogger<DeleteTransactionHeadHandler> _logger = logger;
    private readonly DeleteTransactionHeadValidator _validator = validator;
    private readonly ITransactionHeadRepository _transactionHeadRepository = transactionHeadRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContextProvider;

    public async Task<ServiceResponse> Handle(
        DeleteTransactionHeadCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var result = await _transactionHeadRepository.DeleteTransactionHead(command.Id);

            if (result)
            {
                return ServiceResponse.BuildSuccessResponse(
                    "Transaction Head soft deleted successfully",
                    authCtx.RequestUri
                );
            }

            return ServiceResponse.BuildErrorResponse("Transaction Head not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
}
