using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.TransactionHead;

public class GetTransactionHeadQueryHandler(
    ILogger<GetTransactionHeadQueryHandler> logger,
    GetTransactionHeadQueryValidator validator,
    ITransactionHeadRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetTransactionHeadQuery, QueryRecordResponse<TransactionHeadResponse>>
{
    #region Fields
    private readonly ILogger<GetTransactionHeadQueryHandler> _logger = logger;
    private readonly GetTransactionHeadQueryValidator _validator = validator;
    private readonly ITransactionHeadRepository _repository = repository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly IMapper _mapper = mapper;

    #endregion
    #region ctor
    #endregion

    #region Methods
    public async Task<QueryRecordResponse<TransactionHeadResponse>> Handle(
        GetTransactionHeadQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();
            var result = await _repository.FindAsync(request.Id);
            var transactionHeadResponse = _mapper.Map<TransactionHeadResponse>(result);

            return QueryRecordResponse<TransactionHeadResponse>.BuildSuccessResponse(
                transactionHeadResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return QueryRecordResponse<TransactionHeadResponse>.BuildErrorResponse(
                _authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
