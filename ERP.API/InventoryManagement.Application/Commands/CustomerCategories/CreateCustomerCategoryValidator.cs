using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.CustomerCategories;

public class CreateCustomerCategoryValidator : AbstractValidator<CreateCustomerCategoryCommand>
{
    private readonly ICustomerCategoryRepository _repository;

    public CreateCustomerCategoryValidator(ICustomerCategoryRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.CategoryName)
            .MustAsync(NotBeAnExistingCategoryName)
            .WithMessage("Category Name already in use");

    }

    private async Task<bool> NotBeAnExistingCategoryName(
        string categoryName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingCustomerCategory(categoryName);
    }
}
