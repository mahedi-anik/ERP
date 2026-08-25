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

namespace Identity.Application.Commands.OrganizationScheduleGenerationRules;

public class UpdateOrganizationScheduleGenerationRuleCommandHandler(
    ILogger<UpdateOrganizationScheduleGenerationRuleCommandHandler> logger,
    IValidator<UpdateOrganizationScheduleGenerationRuleCommand> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository repository,
    IMapper mapper
) : IRequestHandler<UpdateOrganizationScheduleGenerationRuleCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateOrganizationScheduleGenerationRuleCommand command,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            await repository.BeginTransactionAsync();

            var organizationPaymentRule =
                await repository.FindAsync<OrganizationScheduleGenerationRule>(command.Id);
            ClassExtensions.MapProperties(
                source: command,
                destination: organizationPaymentRule,
                excludedProperties: [nameof(OrganizationScheduleGenerationRule.Id)]
            );

            await repository.UpdateAsync(organizationPaymentRule);

            await repository.CommitAsync();

            var response = mapper.Map<ScheduleGenerationRuleResponse>(organizationPaymentRule);

            return ServiceResponse.BuildSuccessResponse(
                result: response,
                requestUri: securityContext.RequestUri
            );
        }
        catch (Exception ex)
        {
            await repository.RollbackAsync();
            logger.LogError(ex, "{Message}", ex.Message);

            throw;
        }
    }

    #endregion
}
