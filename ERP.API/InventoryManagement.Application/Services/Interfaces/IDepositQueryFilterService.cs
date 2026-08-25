using System.Linq.Expressions;
using InventoryManagement.Application.DTOs.Results;
using static InventoryManagement.Application.Services.DepositQueryFilterService;

namespace InventoryManagement.Application.Services.Interfaces;

public interface IDepositQueryFilterService
{
    Task<Expression<Func<DepositResult, bool>>> GetDepositsQueryDataFilter(
        DataFilterParams dataParams
    );
}
