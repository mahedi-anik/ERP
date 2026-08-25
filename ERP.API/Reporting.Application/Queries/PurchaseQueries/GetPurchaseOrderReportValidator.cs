using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;

namespace Reporting.Application.Queries.PurchaseQueries;

public class GetPurchaseOrderReportValidator : AbstractValidator<GetPurchaseOrderReportQuery>
{
    private readonly IBaseRepository<PurchaseOrder> _purchaseOrderRepository;

    public GetPurchaseOrderReportValidator(IBaseRepository<PurchaseOrder> purchaseOrderRepository)
    {
        _purchaseOrderRepository = purchaseOrderRepository;

        RuleFor(x => x.PurchaseOrderId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Purchase Order ID is required");

        RuleFor(x => x)
            .MustAsync(ValidatePurchaseOrderExists)
            .WithMessage("Purchase Order not found with the provided ID");
    }

    private async Task<bool> ValidatePurchaseOrderExists(
        GetPurchaseOrderReportQuery query,
        CancellationToken cancellationToken)
    {
        return await _purchaseOrderRepository.ExistAsync(
            po => po.Id == query.PurchaseOrderId);
    }
}