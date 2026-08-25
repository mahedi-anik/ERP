using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Enums;
using InventoryManagement.Application.Commands.PurchaseOrderDetails;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.PurchaseOrders;

public class CreatePurchaseOrderCommandHandler(
    ILogger<CreatePurchaseOrderCommandHandler> logger,
    CreatePurchaseOrderCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IPurchaseOrderRepository repository,
    GenericPurchaseOrderDetialsHandler purchaseOrderDetialsHandler,
    IIDGenerationService idGenerationService,
    IMapper mapper
) : IRequestHandler<CreatePurchaseOrderCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        CreatePurchaseOrderCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var purchaseOrder = mapper.Map<PurchaseOrder>(command);

            purchaseOrder.ChallanNo = await idGenerationService.GenerateIDAsync(ModuleTypeEnum.PurchaseOrder);

            var result = await repository.CreatePurchaseOrder(purchaseOrder);

            // Save PurchaseOrderDetails after the PurchaseOrder is created
            if (command.PurchaseOrderDetails != null && command.PurchaseOrderDetails.Any())
            {
                await SaveAdditionalInformation(command, purchaseOrder, authCtx.User.Id);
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
        CreatePurchaseOrderCommand command,
        PurchaseOrder purchaseOrder,
        string userId)
    {
        // Pass all required parameters: branchId, purchaseOrderId, and the list of details
        await purchaseOrderDetialsHandler.Handle(
            command.BranchId!,
            purchaseOrder.Id,
            command.PurchaseOrderDetails!);
    }


    #endregion
}
