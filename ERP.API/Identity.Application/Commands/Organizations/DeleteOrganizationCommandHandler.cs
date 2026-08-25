using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Organizations;

public class DeleteOrganizationCommandHandler(
    ILogger<DeleteOrganizationCommandHandler> logger,
    IValidator<DeleteOrganizationCommand> validator,
    IGenericRepository repository,
    IAuthenticationContextProvider securityContextProvider
) : IRequestHandler<DeleteOrganizationCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        DeleteOrganizationCommand command,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(command);
            validationResult.EnsureValidation();

            await repository.BeginTransactionAsync();

            var organization = await repository.FindAsync<Organization>(id: command.Id);

            // only delete an organization if all relevant data and it's usage statistics gets deleted
            if (await DeleteAllOrganizationalData(organization.Id))
            {
                await repository.DeleteByIdAsync<Organization>(command.Id);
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

    private async Task<bool> DeleteAllOrganizationalData(string organizationId)
    {
        //// delete all Organizational Deposits.
        //await repository.DeleteAsync<Deposit>(x => x.OrganizationId == organizationId);

        //// delete all Organizational Accounts.
        //await repository.DeleteAsync<Account>(x => x.OrganizationId == organizationId);

        //// delete all Organizational Members.
        //await repository.DeleteAsync<Member>(x => x.OrganizationId == organizationId);

        // remove organization usage statistics data.
        await repository.DeleteAsync<OrganizationUsageStatistics>(x =>
            x.OrganizationId == organizationId
        );

        var users = await repository.FindAllAsync<AppUser>(x => x.OrganizationId == organizationId);

        var userIds = users.Records.Select(x => x.Id).ToArray();

        var roles = await repository.FindAllAsync<AppRole>(x => x.OrganizationId == organizationId);

        var roleIds = roles.Records.Select(x => x.Id).ToArray();

        // remove organization User role map data.
        await repository.DeleteAsync<OrganizationFeatureMap>(x =>
            x.OrganizationId == organizationId
        );

        // remove organization User role map data.
        await repository.DeleteAsync<UserRoleMap>(x =>
            userIds.Contains(x.UserId) || roleIds.Contains(x.RoleId)
        );

        // remove organization Role data.
        await repository.DeleteAsync<AppRole>(x => x.OrganizationId == organizationId);

        // remove organization User data.
        await repository.DeleteAsync<AppUser>(x => x.OrganizationId == organizationId);

        return true;
    }

    #endregion
}
