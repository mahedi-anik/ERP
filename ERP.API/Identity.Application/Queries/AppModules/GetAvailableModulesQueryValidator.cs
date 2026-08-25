using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Queries.AppModules;

public class GetAvailableModulesQueryValidator(IRoleRepository roleRepository)
    : AbstractValidator<GetAvailableModulesQuery> { }
