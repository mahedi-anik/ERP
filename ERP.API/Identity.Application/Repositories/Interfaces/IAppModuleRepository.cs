using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;

namespace Identity.Application.Repositories.Interfaces;

public interface IAppModuleRepository : IBaseRepository<AppModule>
{
    Task<List<AppModule>> GetAvailableModulesWithFeatures();
}
