using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.UnitOfMeasurements;

public class CreateUnitOfMeasurementValidator : AbstractValidator<CreateUnitOfMeasurementCommand>
{
    private readonly IUnitOfMeasurementRepository _repository;

    public CreateUnitOfMeasurementValidator(IUnitOfMeasurementRepository repository)
    {
        _repository = repository;


        RuleFor(x => x.SequenceId)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeAnExistingSequenceId)
            .WithMessage("Id already exists");

        RuleFor(x => x.MeasurementName)
           .MustAsync(NotBeAnExistingUnitOfMeasurement)
           .WithMessage("Measurement Name already in use");
    }

    private async Task<bool> NotBeAnExistingUnitOfMeasurement(
        string measurementName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingUnitOfMeasurement(measurementName);
    }

    private async Task<bool> NotBeAnExistingSequenceId(
        int? sequenceId,
        CancellationToken cancellationToken
    )
    {
        return !await _repository.IsSequenceIdExisting(sequenceId);
    }
}
