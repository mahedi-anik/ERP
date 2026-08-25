using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Products;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    private readonly IProductRepository _repository;

    public UpdateProductCommandValidator(IProductRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id).NotNull().NotEmpty().WithMessage("ID is not valid.");

        RuleFor(x => x.ProductName).NotNull().NotEmpty();
        RuleFor(x => x.ProductCategoryId).NotNull().NotEmpty();
        RuleFor(x => x.ProductBrandId).NotNull().NotEmpty();
        RuleFor(x => x.UnitMeasurementId).NotNull().NotEmpty();
    }
}
