using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentsQuery : GenericDetailsPaginatedQueryBase<AdjustmentResponse>
{
    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}
