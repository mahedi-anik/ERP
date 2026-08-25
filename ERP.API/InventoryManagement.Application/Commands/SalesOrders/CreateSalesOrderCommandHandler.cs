using Application.DataModel.Context;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Enums;
using InventoryManagement.Application.Commands.SalesOrderDetails;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using InventoryManagement.Application.Services.IServices;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.SalesOrders;

public class CreateSalesOrderCommandHandler(
    ILogger<CreateSalesOrderCommandHandler> logger,
    CreateSalesOrderCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    ISalesOrderRepository repository,
    GenericSalesOrderDetialsHandler salesOrderDetialsHandler,
    IIDGenerationService idGenerationService,
    IStockQueryService stockQueryService,
    ApplicationDbContext dbContext,
    IMapper mapper
) : IRequestHandler<CreateSalesOrderCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        CreateSalesOrderCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            // Validate stock availability for each product with specific warehouse
            if (command.SalesOrderDetails != null && command.SalesOrderDetails.Any())
            {
                foreach (var detail in command.SalesOrderDetails)
                {
                    var isAvailable = await stockQueryService.ValidateStockForSalesOrder(
                        detail.ProductId,
                        command.BranchId,
                        detail.WareHouseId,
                        detail.Quantity);

                    if (!isAvailable)
                    {
                        var product = await dbContext.Products
                            .FirstOrDefaultAsync(p => p.Id == detail.ProductId, cancellationToken);

                        var warehouse = await dbContext.Warehouses
                            .FirstOrDefaultAsync(w => w.Id == detail.WareHouseId, cancellationToken);

                        throw new InvalidOperationException(
                            $"Insufficient stock for product: {product?.ProductName ?? detail.ProductId} " +
                            $"in warehouse: {warehouse?.WarehouseName ?? detail.WareHouseId}. " +
                            $"Requested: {detail.Quantity}");
                    }
                }
            }

            var salesOrder = mapper.Map<SalesOrder>(command);

            salesOrder.InvoiceNo = await idGenerationService.GenerateIDAsync(ModuleTypeEnum.SalesOrder);

            var result = await repository.CreateSalesOrder(salesOrder);

            // Save SalesOrderDetails after the SalesOrder is created
            if (command.SalesOrderDetails != null && command.SalesOrderDetails.Any())
            {
                await SaveAdditionalInformation(command, salesOrder, authCtx.User.Id);
            }

            var salesOrderResponse = mapper.Map<SalesOrderResponse>(result);

            return ServiceResponse.BuildSuccessResponse(salesOrderResponse, authCtx.RequestUri);

        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    private async Task SaveAdditionalInformation(
        CreateSalesOrderCommand command,
        SalesOrder salesOrder,
        string userId)
    {
        // Pass all required parameters: branchId, salesOrderId, and the list of details
        await salesOrderDetialsHandler.Handle(
            command.BranchId!,
            salesOrder.Id,
            command.SalesOrderDetails!);
    }


    #endregion
}
