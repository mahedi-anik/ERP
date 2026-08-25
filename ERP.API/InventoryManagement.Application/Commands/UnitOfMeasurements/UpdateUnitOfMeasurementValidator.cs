using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.UnitOfMeasurements;

public class UpdateUnitOfMeasurementValidator : AbstractValidator<UpdateUnitOfMeasurementCommand>
{
    private readonly IUnitOfMeasurementRepository _repository;

    public UpdateUnitOfMeasurementValidator(IUnitOfMeasurementRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.MeasurementName).NotNull().NotEmpty();

    }

}
