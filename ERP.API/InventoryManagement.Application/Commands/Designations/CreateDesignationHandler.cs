using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.HRM;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Designations;

public class CreateDesignationHandler(
    ILogger<CreateDesignationHandler> logger,
    CreateDesignationValidator validator,
    IDesignationRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<CreateDesignationCommand, ServiceResponse>
{
    #region Methods
    public async Task<ServiceResponse> Handle(
        CreateDesignationCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var designation = mapper.Map<Designation>(command);

            var result = await repository.CreateDesignation(designation);

            var designationResponse = mapper.Map<DesignationResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                designationResponse,
                authCtx.RequestUri
            );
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
