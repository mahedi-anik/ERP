using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using Identity.Application.Services.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Users;

public class AddUserCommandHandler(
    ILogger<AddUserCommandHandler> logger,
    AddUserCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IUserDomainService userDomainService,
    IGenericRepository genericRepository,
    IMapper mapper
) : IRequestHandler<AddUserCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        AddUserCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var user = mapper.Map<AppUser>(command);

            await genericRepository.BeginTransactionAsync();

            var result = await userDomainService.CreateUser(
                user: user,
                password: CommonConstants.DEFAULT_PASSWORD,
                roles: command.Roles
            );

            await genericRepository.CommitAsync();

            var userResponse = mapper.Map<UserResponse>(result);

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
