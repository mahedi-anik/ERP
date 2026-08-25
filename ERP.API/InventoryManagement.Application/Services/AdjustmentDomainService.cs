using AutoMapper;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using InventoryManagement.Application.Commands.Transactions.Adjustments;
using InventoryManagement.Application.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace InventoryManagement.Application.Services;

public class AdjustmentDomainService(
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper,
    IGenericRepository genericRepository,
    IPaymentTransactionService paymentTransactionService,
    IDashboardDomainService dashboardDomainService,
    IWorkFlowTranService workFlowTranService
) : IAdjustmentDomainService
{
    #region Methods

    #region Public

    public async Task<Adjustment> AddAdjustment(AddAdjustmentCommand command)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var adjustment = PrepareAdjustmentForAdd(command);

        await genericRepository.InsertAsync(adjustment);

        //await paymentTransactionService.DoAdjustmentTransaction(adjustment: adjustment);

        #region WF & Notification

        command.WFTransactionModel.SourceId = adjustment.Id;
        command.WFTransactionModel.CurrentUserId = authCtx.User.Id;
        command.WFTransactionModel.Variables = [adjustment, adjustment.Items];

        command.Entity = adjustment;
        var status = await workFlowTranService.DoWorkFlowTransaction(command);
        adjustment.Status = status;

        #endregion

        await dashboardDomainService.DeleteDashboard(organizationId: authCtx.GetOrganizationId());

        return adjustment;
    }

    public async Task<Adjustment> UpdateAdjustment(UpdateAdjustmentCommand command)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        // Include AdjustmentItems.
        Func<IQueryable<Adjustment>, IIncludableQueryable<Adjustment, object>> includes = query =>
            query.Include(r => r.Items);

        var adjustment = await genericRepository.FindAsync(id: command.Id, includes: includes);

        PrepareAdjustmentFroUpdate(command: command, adjustment: adjustment);

        await genericRepository.UpdateAsync(adjustment);

        await paymentTransactionService.EditAdjustmentTransaction(adjustment);

        #region WF & Notification related

        command.WFTransactionModel.SourceId = adjustment.Id;
        command.WFTransactionModel.CurrentUserId = authCtx.User.Id;
        command.WFTransactionModel.Variables = [adjustment, adjustment.Items];

        command.Entity = adjustment;
        var status = await workFlowTranService.DoWorkFlowTransaction(command);
        adjustment.Status = status;

        #endregion

        await dashboardDomainService.DeleteDashboard(organizationId: authCtx.GetOrganizationId());

        return adjustment;
    }

    #endregion

    #region Private

    private Adjustment PrepareAdjustmentForAdd(AddAdjustmentCommand command)
    {
        var adjustment = mapper.Map<Adjustment>(command);

        foreach (var item in adjustment.Items)
        {
            item.Id = Guid.NewGuid().ToString();
            item.Adjustment = adjustment;
        }

        return adjustment;
    }

    private void PrepareAdjustmentFroUpdate(UpdateAdjustmentCommand command, Adjustment adjustment)
    {
        ClassExtensions.MapProperties(
            source: command,
            destination: adjustment,
            excludedProperties: [nameof(Adjustment.Items)]
        );

        if (adjustment.Items.Count > 0)
            genericRepository.RemoveRange([.. adjustment.Items]);

        foreach (var itemRequest in command.Items)
        {
            var lineItem = new AdjustmentItem();

            ClassExtensions.MapProperties(
                source: itemRequest,
                destination: lineItem,
                excludedProperties: [nameof(AdjustmentItem.Id)]
            );

            adjustment.Items.Add(lineItem);
        }
    }

    #endregion

    #endregion
}
