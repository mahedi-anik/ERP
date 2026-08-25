using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.System;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Base.Application.Commands;

public class GenericFileUploadCommandHandler(
    ILogger<GenericFileUploadCommandHandler> logger,
    GenericFileUploadCommandValidator validator,
    IUploadFileRepository FileUploadRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GenericFileUploadCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        GenericFileUploadCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var FileUpload = mapper.Map<FileUpload>(command);

            var result = await FileUploadRepository.CreateFileUpload(FileUpload);

            var FileUploadResponse = mapper.Map<FileUploadResponse>(result);

            return ServiceResponse.BuildSuccessResponse(FileUploadResponse, authCtx.RequestUri);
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
