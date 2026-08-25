using Base.Domain.Enums;

namespace Accounting.Application.DTOs.Responses;

public class VoucherMinimalResponse
{
    public string Id { get; set; } = string.Empty;

    public string? VoucherNo { get; set; }

    public DateTime? Date { get; set; }

    public decimal Amount { get; set; }
}

public class VoucherResponse : VoucherMinimalResponse
{
    public string AccountHeadTypeId { get; set; } = string.Empty;

    public string AccountHeadTypeName { get; set; } = string.Empty;

    public string AccountSubHeadTypeId { get; set; } = string.Empty;

    public string AccountSubHeadTypeName { get; set; } = string.Empty;

    public string? PartyName { get; set; }

    public PaymentMode PaymentMode { get; set; }

    public string PaymentTypeId { get; set; } = string.Empty;

    public string? PaymentTypeName { get; set; }

    public string? ChequeNumber { get; set; }

    public string? TransactionReference { get; set; }

    //public string? StudentTransactionId { get; set; }

    public VoucherType? VoucherType { get; set; }

    //public AccountHeadTypes? AccountHeadTypes { get; set; }

    //public AccountSubHeadTypes? AccountSubHeadTypes { get; set; }

    public List<VoucherItemResponse>? Items { get; set; }
}
