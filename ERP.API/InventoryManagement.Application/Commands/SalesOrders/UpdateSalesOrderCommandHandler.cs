using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.Commands.SalesOrderDetails;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.SalesOrders;

public class UpdateSalesOrderCommandHandler(
    ILogger<UpdateSalesOrderCommandHandler> logger,
    UpdateSalesOrderCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    ISalesOrderRepository repository,
    GenericSalesOrderDetialsHandler salesOrderDetialsHandler,
    IMapper mapper
) : IRequestHandler<UpdateSalesOrderCommand, ServiceResponse>
{
    public async Task<ServiceResponse> Handle(
        UpdateSalesOrderCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            // Validate the command
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var existingSalesOrder = await repository.FindAsync(command.Id);

            mapper.Map(command, existingSalesOrder);

            var result = await repository.UpdateSalesOrder(existingSalesOrder);

            if (command.SalesOrderDetails != null)
            {
                await SaveAdditionalInformation(command, existingSalesOrder, authCtx.User.Id);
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
        UpdateSalesOrderCommand command,
        SalesOrder salesOrder,
        string userId)
    {
        await salesOrderDetialsHandler.Handle(
            command.BranchId!,
            salesOrder.Id,
            command.SalesOrderDetails!);
    }
}