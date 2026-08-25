using Application.DataModel.Context;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.System;

namespace Base.Infrastructure.Repositories;

public class ActionGroupRepository(ApplicationDbContext dbContext)
    : BaseRepository<ActionGroup>(dbContext),
        IActionGroupRepository { }
