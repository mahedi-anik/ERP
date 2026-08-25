using Accounting.Application.Repositories.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.Vouchers.CR;

public class DeleteCRVoucherCommandHandler(
    ILogger<DeleteCRVoucherCommandHandler> logger,
    DeleteCRVoucherCommandValidators validator,
    ICRRepository crRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<DeleteCRVoucherCommand, ServiceResponse>
{
    private readonly ILogger<DeleteCRVoucherCommandHandler> _logger = logger;
    private readonly DeleteCRVoucherCommandValidators _validator = validator;
    private readonly ICRRepository _crRepository = crRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContextProvider;

    public async Task<ServiceResponse> Handle(
        DeleteCRVoucherCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var result = await _crRepository.DeleteCRVoucher(command.Id);

            if (result)
            {
                return ServiceResponse.BuildSuccessResponse(
                    "Credit Voucher soft deleted successfully",
                    authCtx.RequestUri
                );
            }

            return ServiceResponse.BuildErrorResponse("Credit Voucher not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
}
