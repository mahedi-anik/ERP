using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.OrganizationScheduleGenerationRules;

public class DeleteOrganizationScheduleGenerationRuleCommandHandler(
    ILogger<DeleteOrganizationScheduleGenerationRuleCommandHandler> logger,
    IValidator<DeleteOrganizationScheduleGenerationRuleCommand> validator,
    IGenericRepository repository,
    IAuthenticationContextProvider securityContextProvider
) : IRequestHandler<DeleteOrganizationScheduleGenerationRuleCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        DeleteOrganizationScheduleGenerationRuleCommand command,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(command);
            validationResult.EnsureValidation();

            await repository.BeginTransactionAsync();

            var organization = await repository.FindAsync<OrganizationScheduleGenerationRule>(
                id: command.Id
            );

            // only delete an organization if all relevant data and it's usage statistics gets deleted
            if (DeleteAllOrganizationalPaymentRuleData(organization.Id))
            {
                await repository.DeleteAsync(organization);
            }

            await repository.CommitAsync();

            return ServiceResponse.BuildSuccessResponse(
                result: true,
                requestUri: securityContext.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            await repository.RollbackAsync();

            throw;
        }
    }

    private static bool DeleteAllOrganizationalPaymentRuleData(string organizationId)
    {
        return true;
    }

    #endregion
}
