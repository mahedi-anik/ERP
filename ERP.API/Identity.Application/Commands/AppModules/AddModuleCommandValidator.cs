using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.AppModules;

public class AddModuleCommandValidator(IAppFeatureRepository AppFeatureRepository)
    : AbstractValidator<AddModuleCommand>
{

    //private bool BeAnExistingRequestUri(string requestUri)
    //{
    //    return EndpointRoutes.GetEndpointRoutes().Contains(requestUri.ToLower());
    //}

    //private async Task<bool> NotBeAnExistingClaimPermission(AddModuleCommand command, CancellationToken arg2)
    //{
    //    return !await _appFeatureRepository.ExistAsync(f => f.Name == command.Name);
    //}
}
