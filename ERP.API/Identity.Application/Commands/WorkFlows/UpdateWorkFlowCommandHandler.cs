using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.WorkFlows;

public class UpdateWorkFlowCommandHandler(
    ILogger<UpdateWorkFlowCommandHandler> logger,
    UpdateWorkFlowCommandValidator validator,
    IWorkFlowRepository workFlowRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateWorkFlowCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateWorkFlowCommand command,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var workFlow = await workFlowRepository.FindAsync(command.Id);
        var result = await workFlowRepository.UpdateWorkFlow(workFlow);

        var response = mapper.Map<WorkFlowResponse>(result);

        return ServiceResponse.BuildSuccessResponse(response, authCtx.RequestUri);
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return ServiceResponse.BuildErrorResponse(ex.Message);
        //}
    }

    #endregion
}
