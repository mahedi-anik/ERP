using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Identity.Application.Services.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Users;

public class UpdateUserCommandHandler(
    ILogger<UpdateUserCommandHandler> logger,
    UpdateUserCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper,
    IUserDomainService userDomainService,
    IGenericRepository genericRepository
) : IRequestHandler<UpdateUserCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateUserCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            await genericRepository.BeginTransactionAsync();

            var user = await genericRepository.FindAsync<AppUser>(command.Id);

            mapper.Map(command, user);

            user = await userDomainService.UpdateUser(
                user: user,
                roles: [.. command.Roles.Distinct()]
            );

            await userDomainService.UpdateUserEntityMap(
                userId: user.Id,
                memberId: "", // command.MemberId,
                organizationId: command.OrganizationId
            );

            await genericRepository.CommitAsync();

            var userResponse = mapper.Map<UserResponse>(user);

            return ServiceResponse.BuildSuccessResponse(userResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);

            await genericRepository.RollbackAsync();

            throw;
        }
    }

    #endregion
}
