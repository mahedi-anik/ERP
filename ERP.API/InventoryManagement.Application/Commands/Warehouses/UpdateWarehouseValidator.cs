using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Warehouses;

public class UpdateWarehouseValidator : AbstractValidator<UpdateWarehouseCommand>
{
    private readonly IWarehouseRepository _repository;

    public UpdateWarehouseValidator(IWarehouseRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.WarehouseName).NotNull().NotEmpty();

    }

}
