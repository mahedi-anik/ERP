using System.Linq.Expressions;
using Base.Application.Extensions;
using Base.Application.Utilities;
using InventoryManagement.Application.DTOs.Results;
using InventoryManagement.Application.Services.Interfaces;

namespace InventoryManagement.Application.Services;

public class AdjustmentQueryFilterService(
//IEntitySubscriptionSettingHelper entitySubscriptionSettingHelper
) : IAdjustmentQueryFilterService
{
    public record class DataFilterParams(
        string SearchTerm = "",
        DateTime? FromDate = null,
        DateTime? ToDate = null
    );

    public async Task<Expression<Func<AdjustmentResult, bool>>> GetAdjustmentsQueryDataFilter(
        DataFilterParams dataParams
    )
    {
        Expression<Func<AdjustmentResult, bool>> dataFilters = null;

        if (!dataParams.SearchTerm.IsNullOrBlank())
        {
            dataFilters = f =>
                f.Adjustment.ReferenceNumber.ToLower().Contains(dataParams.SearchTerm.ToLower())
                || f.Member.Code.Contains(dataParams.SearchTerm)
                || f.Member.Name.Contains(dataParams.SearchTerm)
                || f.Account.AccountNumber.Contains(dataParams.SearchTerm);
        }

        if (dataParams.FromDate.HasValue)
        {
            dataFilters = dataFilters.And(f =>
                f.Adjustment.AdjustmentDate >= dataParams.FromDate.Value.Date
            );
        }

        if (dataParams.ToDate.HasValue)
        {
            dataFilters = dataFilters.And(f =>
                f.Adjustment.AdjustmentDate <= dataParams.ToDate.Value.Date
            );
        }

        //dataFilters =
        //    await organizationalContextDataFilterHelper.AddOrganizationalContextDataFilter(
        //        dataFilters: dataFilters
        //    );

        //var memberids = await entitySubscriptionSettingHelper.GetSubscribedEntityIdsAsync(
        //    EntityTypeEnum.Member
        //);

        //dataFilters = dataFilters.And(x => memberids.Contains(x.MemberId));

        return dataFilters;
    }
}
