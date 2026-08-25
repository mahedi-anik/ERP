using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.FinancialYear;

public class UpdateFinancialYearCommandHandler(
    ILogger<UpdateFinancialYearCommandHandler> logger,
    UpdateFinancialYearCommandValidator validator,
    IFinancialYearRepository financialYearRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateFinancialYearCommand, ServiceResponse>
{
    #region Fields
    private readonly ILogger<UpdateFinancialYearCommandHandler> _logger = logger;
    private readonly UpdateFinancialYearCommandValidator _validator = validator;
    private readonly IFinancialYearRepository _financialYearRepository = financialYearRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region Ctor
    #endregion

    #region Methods
    public async Task<ServiceResponse> Handle(
        UpdateFinancialYearCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var financialYear = _mapper.Map<Base.Domain.Entities.Accounting.FinancialYear>(command);

            var result = await _financialYearRepository.UpdateFinancialYear(financialYear);
            var financialYearResponse = _mapper.Map<FinancialYearResponse>(result);

            return ServiceResponse.BuildSuccessResponse(financialYearResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
    #endregion
}
