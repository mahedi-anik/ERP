using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.TransactionHead;

public class UpdateTransactionHeadHandler(
    ILogger<UpdateTransactionHeadHandler> logger,
    UpdateTransactionHeadValidator validator,
    ITransactionHeadRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateTransactionHeadCommand, ServiceResponse>
{
    #region Fields
    private readonly ILogger<UpdateTransactionHeadHandler> _logger = logger;
    private readonly UpdateTransactionHeadValidator _validator = validator;
    private readonly ITransactionHeadRepository _repository = repository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region Ctor
    #endregion


    #region Methods
    public async Task<ServiceResponse> Handle(
        UpdateTransactionHeadCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();
            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var TransactionHead = _mapper.Map<Base.Domain.Entities.Accounting.TransactionHead>(
                command
            );

            var result = await _repository.UpdateTransactionHead(TransactionHead);
            var transactionHeadResponse = _mapper.Map<TransactionHeadResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                transactionHeadResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
    #endregion
}
