using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.ProductBrands;

public class CreateProductBrandValidator : AbstractValidator<CreateProductBrandCommand>
{
    private readonly IProductBrandRepository _repository;

    public CreateProductBrandValidator(IProductBrandRepository repository)
    {
        _repository = repository;


        RuleFor(x => x.SequenceId)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeAnExistingSequenceId)
            .WithMessage("Id already exists");

        RuleFor(x => x.BrandName)
           .MustAsync(NotBeAnExistingProductBrandName)
           .WithMessage("Brand Name already in use");
    }

    private async Task<bool> NotBeAnExistingProductBrandName(
        string brandName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingProductBrand(brandName);
    }

    private async Task<bool> NotBeAnExistingSequenceId(
        int? sequenceId,
        CancellationToken cancellationToken
    )
    {
        return !await _repository.IsSequenceIdExisting(sequenceId);
    }
}
