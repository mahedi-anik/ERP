using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Workflows;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.WorkFlows;

public class AddWorkFlowCommandHandler(
    ILogger<AddWorkFlowCommandHandler> logger,
    AddWorkFlowCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository,
    IMapper mapper,
    IWorkFlowService workFlowService
) : IRequestHandler<AddWorkFlowCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        AddWorkFlowCommand command,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var workFlow = mapper.Map<WorkFlow>(command);

        await workFlowService.SaveWorkFlow(workFlow, authCtx.User.Id);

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
