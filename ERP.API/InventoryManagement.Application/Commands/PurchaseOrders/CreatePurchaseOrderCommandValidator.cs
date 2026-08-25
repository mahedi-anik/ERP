using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.PurchaseOrders;

public class CreatePurchaseOrderCommandValidator : AbstractValidator<CreatePurchaseOrderCommand>
{
    private readonly IPurchaseOrderRepository _repository;

    public CreatePurchaseOrderCommandValidator(IPurchaseOrderRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.BranchId)
            .NotEmpty();

        RuleFor(x => x.SupplierId)
            .NotEmpty();

        RuleFor(x => x.WarehouseId)
            .NotEmpty();

        RuleFor(x => x.PurchaseOrderDetails)
            .NotEmpty();
    }

}