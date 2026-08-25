using MediatR;
using Microsoft.Extensions.Logging;
using Blob.Application.Queries.Validators;
using Blob.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Services.Interfaces;
using Base.Application.Providers.Interfaces;

namespace Blob.Application.Queries.Handlers;

public class DownloadFileQueryHandler(
    ILogger<DownloadFileQueryHandler> logger,
    DownloadFileQueryValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IStorageService storageService) : IRequestHandler<DownloadFileQuery, BlobFileResponse>
{
    public async Task<BlobFileResponse> Handle(DownloadFileQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var result = await storageService.GetFileStream(request.FileId);
            result.file.FileStream = result.fileStream;

            var blobResponse = BlobFileResponse.Map(result.file);

            return blobResponse;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return new BlobFileResponse();
        }
    }
}
