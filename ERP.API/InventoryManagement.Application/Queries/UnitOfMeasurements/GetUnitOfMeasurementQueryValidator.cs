using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.UnitOfMeasurements;

public class GetUnitOfMeasurementQueryValidator(IUnitOfMeasurementRepository repository)
    : AbstractValidator<GetUnitOfMeasurementQuery>
{ }
