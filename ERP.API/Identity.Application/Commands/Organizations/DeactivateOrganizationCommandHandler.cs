using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Organizations;

public class DeactivateOrganizationCommandHandler(
    ILogger<DeactivateOrganizationCommandHandler> logger,
    IValidator<DeactivateOrganizationCommand> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository genericRepository
) : IRequestHandler<DeactivateOrganizationCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        DeactivateOrganizationCommand command,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(command);
            validationResult.EnsureValidation();

            await genericRepository.BeginTransactionAsync();

            await DeactivateAllOrganizationalData(command);

            await genericRepository
                .GetAsQueryable<Organization>()
                .Where(x => x.Id == command.Id)
                .ExecuteUpdateAsync(
                    update => update.SetProperty(x => x.IsActive, false),
                    cancellationToken: cancellationToken
                );

            await genericRepository.CommitAsync();

            return ServiceResponse.BuildSuccessResponse(
                result: true,
                requestUri: securityContext.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            await genericRepository.RollbackAsync();

            throw;
        }
    }

    private async Task DeactivateAllOrganizationalData(DeactivateOrganizationCommand command)
    {
        // Deactivate all Users of the Organization.
        await genericRepository
            .GetAsQueryable<AppUser>()
            .Where(x => x.OrganizationId == command.Id)
            .ExecuteUpdateAsync(update => update.SetProperty(x => x.IsActive, false));
    }

    #endregion
}
