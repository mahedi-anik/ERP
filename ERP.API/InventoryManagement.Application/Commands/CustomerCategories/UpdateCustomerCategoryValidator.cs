using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.CustomerCategories;

public class UpdateCustomerCategoryValidator : AbstractValidator<UpdateCustomerCategoryCommand>
{
    private readonly ICustomerCategoryRepository _repository;

    public UpdateCustomerCategoryValidator(ICustomerCategoryRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.CategoryName).NotNull().NotEmpty();

    }

}
