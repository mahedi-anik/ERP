using AutoMapper;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.PurchaseOrderDetails;

public class GenericPurchaseOrderDetialsHandler(
    IMapper mapper,
    IPurchaseOrderDetailRepository repository,
    IAuthenticationContextProvider authenticationContextProvider)
{
    private readonly IMapper _mapper = mapper;
    private readonly IPurchaseOrderDetailRepository _repository = repository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContextProvider;

    public async Task Handle(string branchId, string purchaseOrderId, List<CreatePurchaseOrderDetailCommand> purchaseList)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();

        // Delete existing details
        await _repository.DeleteAsync(x =>
            x.PurchaseOrder != null &&
            x.PurchaseOrder.BranchId == branchId &&
            x.PurchaseOrderId == purchaseOrderId);

        if (purchaseList != null && purchaseList.Any())
        {
            // Map the commands to entities
            var purchaseOrderDetails = _mapper.Map<List<PurchaseOrderDetail>>(purchaseList);

            foreach (var detail in purchaseOrderDetails)
            {
                detail.PurchaseOrderId = purchaseOrderId;
                detail.CreatedBy = authCtx.User.Id;
                detail.CreatedDate = DateTime.UtcNow;

                // Ensure decimal values are not null
                detail.UnitPrice = detail.UnitPrice ?? 0;
                detail.TotalPrice = detail.TotalPrice ?? 0;
                detail.UnitVAT = detail.UnitVAT ?? 0;
                detail.TotalVAT = detail.TotalVAT ?? 0;
            }

            await _repository.AddRangeAsync(purchaseOrderDetails);
            await _repository.SaveChangesAsync();
        }
    }
}
