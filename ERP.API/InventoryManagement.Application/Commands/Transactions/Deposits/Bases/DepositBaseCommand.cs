using Base.Domain.Enums;

namespace InventoryManagement.Application.Commands.Transactions.Deposits.Bases;

public class DepositBaseCommand
{
    public DateTime DepositDate { get; set; }

    public PaymentModeEnum PaymentMode { get; set; }

    public decimal Amount { get; set; }

    public DepositType DepositType { get; set; }

    public string ReferenceNumber { get; set; }

    public string Remarks { get; set; }

    public int SequenceId { get; set; }
}
