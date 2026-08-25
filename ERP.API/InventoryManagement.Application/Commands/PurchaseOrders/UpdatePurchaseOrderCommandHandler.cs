using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.Commands.PurchaseOrderDetails;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.PurchaseOrders;

public class UpdatePurchaseOrderCommandHandler(
    ILogger<UpdatePurchaseOrderCommandHandler> logger,
    UpdatePurchaseOrderCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IPurchaseOrderRepository repository,
    GenericPurchaseOrderDetialsHandler purchaseOrderDetialsHandler,
    IMapper mapper
) : IRequestHandler<UpdatePurchaseOrderCommand, ServiceResponse>
{
    public async Task<ServiceResponse> Handle(
        UpdatePurchaseOrderCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            // Validate the command
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var existingPurchaseOrder = await repository.FindAsync(command.Id);

            mapper.Map(command, existingPurchaseOrder);

            var result = await repository.UpdatePurchaseOrder(existingPurchaseOrder);

            if (command.PurchaseOrderDetails != null)
            {
                await SaveAdditionalInformation(command, existingPurchaseOrder, authCtx.User.Id);
            }
            var purchaseOrderResponse = mapper.Map<PurchaseOrderResponse>(result);

            return ServiceResponse.BuildSuccessResponse(purchaseOrderResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    private async Task SaveAdditionalInformation(
        UpdatePurchaseOrderCommand command,
        PurchaseOrder purchaseOrder,
        string userId)
    {
        await purchaseOrderDetialsHandler.Handle(
            command.BranchId!,
            purchaseOrder.Id,
            command.PurchaseOrderDetails!);
    }
}