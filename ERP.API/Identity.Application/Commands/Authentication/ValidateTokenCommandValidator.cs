using Base.Application.Extensions;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.Authentication;

public class ValidateTokenCommandValidator : AbstractValidator<ValidateTokenCommand>
{
    private readonly IAuthTokenRepository _authTokenRepository;

    public ValidateTokenCommandValidator(IAuthTokenRepository authTokenRepository)
    {
        _authTokenRepository = authTokenRepository;

        RuleFor(x => x.RefreshToken).NotNull().NotEmpty();
        RuleFor(x => x)
            .MustAsync(BeAnExistingRefreshToken)
            .WithMessage("Refresh token doesn't exists.")
            .When(x => !x.RefreshToken.IsNullOrBlank());
    }

    private async Task<bool> BeAnExistingRefreshToken(
        ValidateTokenCommand command,
        CancellationToken arg2
    )
    {
        return await _authTokenRepository.BeAnExistingRefreshToken(
            refreshToken: command.RefreshToken
        );
    }
}
