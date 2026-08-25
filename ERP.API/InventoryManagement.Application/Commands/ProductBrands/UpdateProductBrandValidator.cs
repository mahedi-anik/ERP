using FluentValidation;
using InventoryManagement.Application.Commands.ProductCategories;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.ProductBrands;

public class UpdateProductCategoryValidator : AbstractValidator<UpdateProductCategoryCommand>
{
    private readonly IProductCategoryRepository _repository;

    public UpdateProductCategoryValidator(IProductCategoryRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.CategoryName).NotNull().NotEmpty();
    }
}
