using Base.Domain.Enums;
using FluentValidation;

namespace Base.Application.Commands;

public class GenericFileUploadsCommandValidator : AbstractValidator<GenericFileUploadsCommand>
{
    public GenericFileUploadsCommandValidator()
    {
        RuleFor(x => x.EntityId)
            .NotNull().NotEmpty()
            .WithMessage("EntityId must have value.");

        RuleFor(x => x.EntityType)
            .Must(y => Enum.IsDefined(typeof(EntityTypeEnum), y))
            .WithMessage("EntityType must have value.");

        RuleForEach(x => x.Items)
            .Must(y => !string.IsNullOrEmpty(y.FileName))
            .WithMessage("FileName must have value.");

        RuleForEach(x => x.Items)
            .Must(y => !string.IsNullOrEmpty(y.FileStream))
            .WithMessage("FileStream must have value.");
    }
}
