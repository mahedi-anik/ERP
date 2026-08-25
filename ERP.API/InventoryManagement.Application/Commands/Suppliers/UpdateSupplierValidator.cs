using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Suppliers;

public class UpdateSupplierValidator : AbstractValidator<UpdateSupplierCommand>
{
    private readonly ISupplierRepository _repository;

    public UpdateSupplierValidator(ISupplierRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.SupplierName).NotNull().NotEmpty();

    }

}
