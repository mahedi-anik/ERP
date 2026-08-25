using Base.Domain.Entities.Base;
using Base.Domain.Entities.Interface;

namespace InventoryManagement.Application.DTOs.Results;

public class AdjustmentResult : OrganizationalEntityBase, IMemberOrganizationalEntityBase
{
    public AdjustmentResult() { }

    public Adjustment Adjustment { get; set; }

    public string MemberId { get; set; }

    public Member Member { get; set; }

    public string AccountId { get; set; }

    public Account Account { get; set; }
}
