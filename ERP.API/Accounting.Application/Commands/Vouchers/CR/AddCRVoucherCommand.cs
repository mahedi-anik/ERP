using Accounting.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using MediatR;

namespace Accounting.Application.Commands.Vouchers.CR;

public class AddCRVoucherCommand : IRequest<ServiceResponse>
{
    //public string VoucherNo { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public string AccountHeadTypeId { get; set; } = string.Empty;

    public string AccountSubHeadTypeId { get; set; } = string.Empty;

    public string PartyName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public PaymentMode PaymentMode { get; set; } // Enum instead of string

    public string PaymentTypeId { get; set; } = string.Empty;

    public string? ChequeNumber { get; set; } // Nullable, used for cheque payments

    public string? TransactionReference { get; set; } // For UPI, Bank Transfers, etc.

    public VoucherType VoucherType { get; set; } // Credit, Debit, Contra, etc.

    public List<VoucherItemRequest> Items { get; set; } = [];
}
