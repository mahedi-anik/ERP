using FluentValidation;
using InventoryManagement.Application.Commands.ProductBrands;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.ProductCategories;

public class UpdateProductBrandValidator : AbstractValidator<UpdateProductBrandCommand>
{
    private readonly IProductBrandRepository _repository;

    public UpdateProductBrandValidator(IProductBrandRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.BrandName).NotNull().NotEmpty();
    }
}
