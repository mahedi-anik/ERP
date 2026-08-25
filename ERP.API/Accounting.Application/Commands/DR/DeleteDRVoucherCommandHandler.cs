using Accounting.Application.Repositories.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.DR;

public class DeleteDRVoucherCommandHandler(
    ILogger<DeleteDRVoucherCommandHandler> logger,
    DeleteDRVoucherCommandValidators validator,
    IDRRepository drRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<DeleteDRVoucherCommand, ServiceResponse>
{
    private readonly ILogger<DeleteDRVoucherCommandHandler> _logger = logger;
    private readonly DeleteDRVoucherCommandValidators _validator = validator;
    private readonly IDRRepository _drRepository = drRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContextProvider;

    public async Task<ServiceResponse> Handle(
        DeleteDRVoucherCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var result = await _drRepository.DeleteDRVoucher(command.VoucherNo);

            if (result)
            {
                return ServiceResponse.BuildSuccessResponse(
                    "Debit Voucher soft deleted successfully",
                    authCtx.RequestUri
                );
            }

            return ServiceResponse.BuildErrorResponse("Debit Voucher not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
}
