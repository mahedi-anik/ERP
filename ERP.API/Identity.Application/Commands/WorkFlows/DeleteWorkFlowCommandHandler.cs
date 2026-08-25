using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.WorkFlows;

public class DeleteWorkFlowCommandHandler(
    ILogger<DeleteWorkFlowCommandHandler> logger,
    DeleteWorkFlowCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IWorkFlowRepository workFlowRepository
) : IRequestHandler<DeleteWorkFlowCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        DeleteWorkFlowCommand command,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        await workFlowRepository.DeleteByIdAsync(id: command.Id);

        return ServiceResponse.BuildSuccessResponse(true, authCtx.RequestUri);
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return ServiceResponse.BuildErrorResponse(ex.Message);
        //}
    }

    #endregion
}
