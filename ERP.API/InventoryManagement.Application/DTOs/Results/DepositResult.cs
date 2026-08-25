using Base.Domain.Entities.Base;
using Base.Domain.Entities.Interface;

namespace InventoryManagement.Application.DTOs.Results;

public class DepositResult : OrganizationalEntityBase, IMemberOrganizationalEntityBase
{
    public DepositResult() { }

    public Deposit Deposit { get; set; }

    public string MemberId { get; set; }

    public Member Member { get; set; }

    public string AccountId { get; set; }

    public Account Account { get; set; }
}
