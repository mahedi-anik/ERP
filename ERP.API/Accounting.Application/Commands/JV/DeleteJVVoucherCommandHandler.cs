using Accounting.Application.Repositories.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.JV;

public class DeleteJVVoucherCommandHandler(
    ILogger<DeleteJVVoucherCommandHandler> logger,
    DeleteJVVoucherCommandValidators validator,
    IJVRepository jvRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<DeleteJVVoucherCommand, ServiceResponse>
{
    private readonly ILogger<DeleteJVVoucherCommandHandler> _logger = logger;
    private readonly DeleteJVVoucherCommandValidators _validator = validator;
    private readonly IJVRepository _jvRepository = jvRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContextProvider;

    public async Task<ServiceResponse> Handle(
        DeleteJVVoucherCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var result = await _jvRepository.DeleteJVVoucher(command.VoucherNo);

            if (result)
            {
                return ServiceResponse.BuildSuccessResponse(
                    "Journal Voucher soft deleted successfully",
                    authCtx.RequestUri
                );
            }

            return ServiceResponse.BuildErrorResponse("Journal Voucher not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
}
