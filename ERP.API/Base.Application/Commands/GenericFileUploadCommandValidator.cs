using Base.Application.Repositories.Interfaces;
using FluentValidation;

namespace Base.Application.Commands;

public class GenericFileUploadCommandValidator : AbstractValidator<GenericFileUploadCommand>
{
    private readonly IUploadFileRepository _repository;

    public GenericFileUploadCommandValidator(IUploadFileRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.EntityId).NotNull().NotEmpty();

        RuleFor(x => x)
            .MustAsync(NotBeAnExistingAcademicBackground)
            .WithMessage("Academic Background already in use");
    }

    private async Task<bool> NotBeAnExistingAcademicBackground(
        GenericFileUploadCommand command,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingFileUpload(command.EntityId, command.EntityType);
    }
}
