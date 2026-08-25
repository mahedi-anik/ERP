using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.FinancialYear;

public class CreateFinancialYearCommandHandler(
    ILogger<CreateFinancialYearCommandHandler> logger,
    CreateFinancialYearCommandValidator validator,
    IFinancialYearRepository financialYearRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<CreateFinancialYearCommand, ServiceResponse>
{
    #region Fields
    private readonly ILogger<CreateFinancialYearCommandHandler> _logger = logger;
    private readonly CreateFinancialYearCommandValidator _validator = validator;
    private readonly IFinancialYearRepository _financialYearRepository = financialYearRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;

    #endregion
    #region Ctor

    #endregion

    #region Methods
    public async Task<ServiceResponse> Handle(
        CreateFinancialYearCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var financialYear = _mapper.Map<Base.Domain.Entities.Accounting.FinancialYear>(command);

            var result = await _financialYearRepository.CreateFinancialYear(financialYear);

            var financialYearResponse = _mapper.Map<FinancialYearResponse>(result);

            return ServiceResponse.BuildSuccessResponse(financialYearResponse, authCtx.RequestUri);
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
