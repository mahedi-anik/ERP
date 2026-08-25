using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.AppModules;

public class AddModuleCommandHandler(
    ILogger<AddModuleCommandHandler> logger,
    AddModuleCommandValidator validator,
    IAppModuleRepository moduleRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<AddModuleCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        AddModuleCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var appModule = mapper.Map<AppModule>(command);

            var result = await moduleRepository.InsertAsync(appModule);

            return ServiceResponse.BuildSuccessResponse(result, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }

    #endregion
}
