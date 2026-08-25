using AutoMapper;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.SalesOrderDetails;

public class GenericSalesOrderDetialsHandler(
    IMapper mapper,
    ISalesOrderDetailRepository repository,
    IAuthenticationContextProvider authenticationContextProvider)
{
    private readonly IMapper _mapper = mapper;
    private readonly ISalesOrderDetailRepository _repository = repository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContextProvider;

    public async Task Handle(string branchId, string salesOrderId, List<CreateSalesOrderDetailCommand> salesList)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();

        // Delete existing details
        await _repository.DeleteAsync(x =>
            x.SalesOrder != null &&
            x.SalesOrder.BranchId == branchId &&
            x.SalesOrderId == salesOrderId);

        if (salesList != null && salesList.Any())
        {
            // Map the commands to entities
            var salesOrderDetails = _mapper.Map<List<SalesOrderDetail>>(salesList);

            foreach (var detail in salesOrderDetails)
            {
                detail.SalesOrderId = salesOrderId;
                detail.CreatedBy = authCtx.User.Id;
                detail.CreatedDate = DateTime.UtcNow;

                // Ensure decimal values are not null
                detail.UnitPrice = detail.UnitPrice;
                detail.Discount = detail.Discount;
                detail.TotalPrice = detail.TotalPrice;
                detail.UnitVAT = detail.UnitVAT ?? 0;
                detail.TotalVAT = detail.TotalVAT;
            }

            await _repository.AddRangeAsync(salesOrderDetails);
            await _repository.SaveChangesAsync();
        }
    }
}
