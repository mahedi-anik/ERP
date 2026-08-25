using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Users;

public class DeleteUserCommandHandler(
    ILogger<DeleteUserCommandHandler> logger,
    DeleteUserCommandValidator validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<DeleteUserCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        DeleteUserCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            await genericRepository.BeginTransactionAsync();

            await genericRepository.DeleteAsync<UserRoleMap>(x => x.UserId == command.Id);

            await genericRepository.DeleteAsync<EntitySubscriptionSetting>(x =>
                x.SubscriberId == command.Id && x.SubscriberType == SubscriberType.USER
            );

            var result = await genericRepository.DeleteByIdAsync<AppUser>(command.Id);

            await genericRepository.CommitAsync();

            return ServiceResponse.BuildSuccessResponse(result, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            await genericRepository.RollbackAsync();

            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    #endregion
}
