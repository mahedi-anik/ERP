namespace Accounting.Application.DTOs.Requests;

public class VoucherItemRequest
{
    public string? TransactionHeadId { get; set; }

    public decimal CRAmount { get; set; }

    public decimal DRAmount { get; set; }

    public string Note { get; set; } = string.Empty;

    //public VoucherItemEffect Effect { get; set; } // Credit, Debit
}
