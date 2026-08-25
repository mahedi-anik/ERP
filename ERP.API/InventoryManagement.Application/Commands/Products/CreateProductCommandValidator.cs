using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Products;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    private readonly IProductRepository _repository;

    public CreateProductCommandValidator(IProductRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.BranchId)
            .NotEmpty();

        RuleFor(x => x.ProductBrandId)
            .NotEmpty();

        RuleFor(x => x.ProductCategoryId)
            .NotEmpty();

        RuleFor(x => x.UnitMeasurementId)
            .NotEmpty();

        RuleFor(x => x.ProductName)
            .NotEmpty()
            .MustAsync(NotBeAnExistingProduct)
            .WithMessage("Product Name already in use");
    }

    private async Task<bool> NotBeAnExistingProduct(
        CreateProductCommand command,
        string productName,
        CancellationToken cancellationToken)
    {
        return !await _repository.BeAnExistingProduct(command.BranchId, command.ProductName);
    }
}