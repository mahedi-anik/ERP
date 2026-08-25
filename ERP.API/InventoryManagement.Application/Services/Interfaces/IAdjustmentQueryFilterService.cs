using System.Linq.Expressions;
using InventoryManagement.Application.DTOs.Results;
using static InventoryManagement.Application.Services.AdjustmentQueryFilterService;

namespace InventoryManagement.Application.Services.Interfaces;

public interface IAdjustmentQueryFilterService
{
    Task<Expression<Func<AdjustmentResult, bool>>> GetAdjustmentsQueryDataFilter(
        DataFilterParams dataParams
    );
}
