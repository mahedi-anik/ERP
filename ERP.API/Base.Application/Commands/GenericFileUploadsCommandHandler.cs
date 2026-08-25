using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.System;
using Microsoft.Extensions.Logging;

namespace Base.Application.Commands;

public class GenericFileUploadsCommandHandler(
    ILogger<GenericFileUploadCommandHandler> logger,
    GenericFileUploadsCommandValidator validator,
    IUploadFileRepository fileUploadRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) // : IRequestHandler<GenericFileUploadsCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(GenericFileUploadsCommand command)
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(command);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        await fileUploadRepository.DeleteAsync(x =>
            x.EntityId == command.EntityId && x.EntityType == command.EntityType
        );

        var FileUpload = mapper.Map<List<FileUpload>>(command.Items);

        var result = await fileUploadRepository.CreateFileUploads(FileUpload);

        return ServiceResponse.BuildSuccessResponse(true, authCtx.RequestUri);
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return ServiceResponse.BuildErrorResponse(ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        //}
    }

    #endregion
}
