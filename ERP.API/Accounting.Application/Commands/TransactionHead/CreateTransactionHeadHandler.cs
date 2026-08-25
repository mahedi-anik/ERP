using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.TransactionHead;

public class CreateTransactionHeadHandler(
    ILogger<CreateTransactionHeadHandler> logger,
    CreateTransactionHeadValidator validator,
    ITransactionHeadRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<CreateTransactionHeadCommand, ServiceResponse>
{
    #region Fields
    private readonly ILogger<CreateTransactionHeadHandler> _logger = logger;
    private readonly CreateTransactionHeadValidator _validator = validator;
    private readonly ITransactionHeadRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;

    #endregion
    #region Ctor

    #endregion

    #region Methods
    public async Task<ServiceResponse> Handle(
        CreateTransactionHeadCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var transactionHead = _mapper.Map<Base.Domain.Entities.Accounting.TransactionHead>(
                command
            );

            var result = await _repository.CreateTransactionHead(transactionHead);

            var transactionHeadResponse = _mapper.Map<TransactionHeadResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                transactionHeadResponse,
                authCtx.RequestUri
            );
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
