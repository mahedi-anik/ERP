using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositsQuery : GenericDetailsPaginatedQueryBase<DepositResponse>
{
    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}
