using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.BlobModule;
using Blob.Application.Queries.Validators;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Blob.Application.Queries.Handlers;

public class GetBlobFileQueryHandler(
    ILogger<GetBlobFileQueryHandler> logger,
    GetBlobFileQueryValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IStorageService storageService
) : IRequestHandler<GetBlobFileQuery, QueryRecordResponse<BlobFile>>
{
    public async Task<QueryRecordResponse<BlobFile>> Handle(
        GetBlobFileQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContext.GetAuthenticationContext();
            var result = await storageService.GetBlobFile(request.FileId);

            return QueryRecordResponse<BlobFile>.BuildSuccessResponse(result, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<BlobFile>.BuildErrorResponse(
                authenticationContext.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
