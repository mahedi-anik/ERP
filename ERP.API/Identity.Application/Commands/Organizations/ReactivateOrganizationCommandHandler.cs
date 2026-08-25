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

public class ReactivateOrganizationCommandHandler(
    ILogger<ReactivateOrganizationCommandHandler> logger,
    IValidator<ReactivateOrganizationCommand> validator,
    IGenericRepository repository,
    IAuthenticationContextProvider securityContextProvider
) : IRequestHandler<ReactivateOrganizationCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        ReactivateOrganizationCommand command,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(command);
            validationResult.EnsureValidation();

            await repository.BeginTransactionAsync();

            await ReactivateAllOrganizationalData(command);

            await repository
                .GetAsQueryable<Organization>()
                .Where(x => x.Id == command.Id)
                .ExecuteUpdateAsync(
                    update => update.SetProperty(x => x.IsActive, true),
                    cancellationToken: cancellationToken
                );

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

    private async Task ReactivateAllOrganizationalData(ReactivateOrganizationCommand command)
    {
        // Reactivate all Users of the Organization.
        await repository
            .GetAsQueryable<AppUser>()
            .Where(x => x.OrganizationId == command.Id)
            .ExecuteUpdateAsync(update => update.SetProperty(x => x.IsActive, true));
    }

    #endregion
}
