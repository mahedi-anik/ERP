using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Suppliers;

public class CreateSupplierValidator : AbstractValidator<CreateSupplierCommand>
{
    private readonly ISupplierRepository _repository;

    public CreateSupplierValidator(ISupplierRepository repository)
    {
        _repository = repository;


        RuleFor(x => x.BranchId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.SupplierName)
           .MustAsync(NotBeAnExistingSupplierName)
           .WithMessage("Supplier Name already in use");
    }

    private async Task<bool> NotBeAnExistingSupplierName(
        CreateSupplierCommand command,
        string supplierName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingSupplier(command.BranchId, command.SupplierName);
    }

}
