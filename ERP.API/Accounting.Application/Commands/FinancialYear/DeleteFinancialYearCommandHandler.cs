using Accounting.Application.Repositories.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.FinancialYear;

public class DeleteFinancialYearCommandHandler(
    ILogger<DeleteFinancialYearCommandHandler> logger,
    DeleteFinancialYearCommandValidator validator,
    IFinancialYearRepository financialYearRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<DeleteFinancialYearCommand, ServiceResponse>
{
    private readonly ILogger<DeleteFinancialYearCommandHandler> _logger = logger;
    private readonly DeleteFinancialYearCommandValidator _validator = validator;
    private readonly IFinancialYearRepository _financialYearRepository = financialYearRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContextProvider;

    public async Task<ServiceResponse> Handle(
        DeleteFinancialYearCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var result = await _financialYearRepository.DeleteFinancialYear(command.Id);

            if (result)
            {
                return ServiceResponse.BuildSuccessResponse(
                    "Financial Year soft deleted successfully",
                    authCtx.RequestUri
                );
            }

            return ServiceResponse.BuildErrorResponse("Financial Year not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
}
