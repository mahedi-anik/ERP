using Application.DataModel.Context;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Infrastructure.Repositories;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Infrastructure.Persistence;

public class UserRoleMapRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContext
) : BaseRepository<UserRoleMap>(dbContext), IUserRoleMapRepository { }
