using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.ProductCategories;

public class CreateProductCategoryValidator : AbstractValidator<CreateProductCategoryCommand>
{
    private readonly IProductCategoryRepository _repository;

    public CreateProductCategoryValidator(IProductCategoryRepository repository)
    {
        _repository = repository;


        RuleFor(x => x.SequenceId)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeAnExistingSequenceId)
            .WithMessage("Id already exists");

        RuleFor(x => x.CategoryName)
           .MustAsync(NotBeAnExistingProductCategoryName)
           .WithMessage("Category Name already in use");
    }

    private async Task<bool> NotBeAnExistingProductCategoryName(
        string categoryName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingProductCategory(categoryName);
    }

    private async Task<bool> NotBeAnExistingSequenceId(
        int? sequenceId,
        CancellationToken cancellationToken
    )
    {
        return !await _repository.IsSequenceIdExisting(sequenceId);
    }
}
