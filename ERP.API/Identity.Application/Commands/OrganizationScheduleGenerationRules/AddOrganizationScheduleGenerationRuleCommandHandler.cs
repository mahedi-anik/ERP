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

public class AddOrganizationScheduleGenerationRuleCommandHandler(
    ILogger<AddOrganizationScheduleGenerationRuleCommandHandler> logger,
    IValidator<AddOrganizationScheduleGenerationRuleCommand> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository repository,
    IMapper mapper
) : IRequestHandler<AddOrganizationScheduleGenerationRuleCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        AddOrganizationScheduleGenerationRuleCommand command,
        CancellationToken cancellationToken
    )
    {
        var authCtx = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var organizationPaymentRule = new OrganizationScheduleGenerationRule();

            ClassExtensions.MapProperties(source: command, destination: organizationPaymentRule);

            await repository.InsertAsync(organizationPaymentRule);

            var response = mapper.Map<ScheduleGenerationRuleResponse>(organizationPaymentRule);

            return ServiceResponse.BuildSuccessResponse(
                result: response,
                requestUri: authCtx.RequestUri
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
