using Application.DataModel.Context;
using Base.Domain.Entities.Identity;
using Base.Infrastructure.Repositories;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Infrastructure.Persistence;

public class AppFeatureRepository(ApplicationDbContext dbContext)
    : BaseRepository<AppFeature>(dbContext),
        IAppFeatureRepository { }
