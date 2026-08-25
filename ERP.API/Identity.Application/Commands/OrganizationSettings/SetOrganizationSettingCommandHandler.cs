using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.OrganizationSettings;

public class SetOrganizationSettingCommandHandler(
    ILogger<SetOrganizationSettingCommandHandler> logger,
    IValidator<SetOrganizationSettingCommand> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository repository,
    IMapper mapper
) : IRequestHandler<SetOrganizationSettingCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        SetOrganizationSettingCommand command,
        CancellationToken cancellationToken
    )
    {
        var authCtx = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var organizationSettings = await repository.FindAsync<OrganizationSetting>(f =>
                f.OrganizationId == command.OrganizationId
            );

            if (organizationSettings is null)
            {
                organizationSettings = new OrganizationSetting()
                {
                    OrganizationId = command.OrganizationId,
                };

                repository.Add(organizationSettings);
            }

            ClassExtensions.MapProperties(
                source: command,
                destination: organizationSettings,
                excludedProperties: [nameof(OrganizationSetting.OrganizationId)]
            );

            await repository.SaveChangesAsync();

            var response = mapper.Map<OrganizationSettingResponse>(organizationSettings);

            return ServiceResponse.BuildSuccessResponse(
                result: response,
                requestUri: authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Message}", ex.Message);
            throw;
        }
    }

    #endregion
}
