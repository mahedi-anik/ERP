using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.BlobModule;
using Blob.Application.Commands.Validators;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Blob.Application.Commands.Handlers;

public class UploadBlobFileCommandHandler(
    ILogger<UploadBlobFileCommandHandler> logger,
    UploadBlobFileCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IStorageService storageService
) : IRequestHandler<UploadBlobFileCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        UploadBlobFileCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authctx = authenticationContextProvider.GetAuthenticationContext();

            var blobFile = new BlobFile();

            var file = request.FormFile;
            var extension = "." + file.Name.Split('.')[file.Name.Split('.').Length - 1];
            using (var stream = file.OpenReadStream())
            {
                blobFile = new BlobFile()
                {
                    Name = file.Name,
                    Extension = extension,
                    FileStream = stream.ToString(),
                    StorageType = request.StorageType,
                    Directory = request.FileSubDirectoryType.ToString(),
                };
            }
            var result = await storageService.SaveFile(blobFile);

            return ServiceResponse.BuildSuccessResponse(result, authctx?.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(
                ex.Message,
                authenticationContextProvider.GetAuthenticationContext().RequestUri
            );
        }
    }

    #endregion
}
