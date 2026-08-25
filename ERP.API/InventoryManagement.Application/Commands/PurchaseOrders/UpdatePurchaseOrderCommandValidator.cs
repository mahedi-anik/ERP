using Base.Domain.Entities.InventoryManagement;
using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.PurchaseOrders;

public class UpdatePurchaseOrderCommandValidator : AbstractValidator<UpdatePurchaseOrderCommand>
{
    private readonly IPurchaseOrderRepository _repository;

    public UpdatePurchaseOrderCommandValidator(IPurchaseOrderRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id).NotNull().NotEmpty().WithMessage("ID is not valid.");

        RuleFor(x => x.BranchId).NotNull().NotEmpty();
        RuleFor(x => x.SupplierId).NotNull().NotEmpty();
        RuleFor(x => x.WarehouseId).NotNull().NotEmpty();
        RuleFor(x => x.PurchaseOrderDetails).NotNull().NotEmpty();
    }
}
