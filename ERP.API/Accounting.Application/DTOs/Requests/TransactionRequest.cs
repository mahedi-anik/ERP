using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;

namespace Accounting.Application.DTOs.Requests;

public class TransactionRequest
{
    public string? Id { get; set; }

    public string? TransactionHeadId { get; set; }

    public string? TransactionHeadName { get; set; }

    public DateTime? TransactionDate { get; set; }

    public decimal? CR { get; set; }

    public decimal? DR { get; set; }

    public string? VoucherNo { get; set; }

    public string? Note { get; set; }

    public string? PaymentTypeId { get; set; }

    public string? PaymentTypeName { get; set; }

    //public string? ChequeNo { get; set; }
    //public string? ReferenceNo { get; set; }
    public string? PaymentTransactionId { get; set; }

    public VoucherType? VoucherType { get; set; }

    public AccountHeadTypes? AccountHeadTypes { get; set; }

    public AccountSubHeadTypes? AccountSubHeadTypes { get; set; }

    //public List<PaymentTransaction>? PaymentTransaction { get; set; }
}
