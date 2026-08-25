using Base.Application.Extensions;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.Features;

public class AddFeatureCommandValidator : AbstractValidator<AddFeatureCommand>
{
    private readonly IAppFeatureRepository _appFeatureRepository;

    public AddFeatureCommandValidator(IAppFeatureRepository AppFeatureRepository)
    {
        _appFeatureRepository = AppFeatureRepository;

        RuleFor(x => x.Name).NotNull().NotEmpty();
        RuleFor(x => x)
            .MustAsync(NotBeAnExistingClaimPermission)
            .WithMessage("Name already exists.")
            .When(x => !x.Name.IsNullOrBlank());

        // check if the request uri exists in the web api or not

        //RuleFor(x => x.RequestUri).NotNull().NotEmpty();
        //RuleFor(x => x.RequestUri).Must(BeAnExistingRequestUri).WithMessage("RequestUri doesn't exist.").When(x => !x.RequestUri.IsNullOrBlank());
    }

    //private bool BeAnExistingRequestUri(string requestUri)
    //{
    //    return EndpointRoutes.GetEndpointRoutes().Contains(requestUri.ToLower());
    //}

    private async Task<bool> NotBeAnExistingClaimPermission(
        AddFeatureCommand command,
        CancellationToken arg2
    )
    {
        return !await _appFeatureRepository.ExistAsync(f => f.Name == command.Name);
    }
}
