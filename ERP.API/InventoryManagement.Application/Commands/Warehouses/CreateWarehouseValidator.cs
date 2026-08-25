using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Warehouses;

public class CreateWarehouseValidator : AbstractValidator<CreateWarehouseCommand>
{
    private readonly IWarehouseRepository _repository;

    public CreateWarehouseValidator(IWarehouseRepository repository)
    {
        _repository = repository;


        RuleFor(x => x.BranchId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.WarehouseName)
           .MustAsync(NotBeAnExistingWarehouse)
           .WithMessage("Warehouse Name already in use");
    }

    private async Task<bool> NotBeAnExistingWarehouse(
        CreateWarehouseCommand command,
        string warehousetName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingWarehouse(command.BranchId, command.WarehouseName);
    }

}
