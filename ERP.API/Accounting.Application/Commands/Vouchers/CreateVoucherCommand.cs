using Base.Domain.Enums;
using MediatR;

namespace Accounting.Application.Commands.Vouchers;

public class CreateVoucherCommand : IRequest<string>
{
    public DateTime Date { get; set; } = DateTime.UtcNow;

    public string Account { get; set; } = string.Empty; // Bank Account or Cash

    public string? TransactionHeadId { get; set; }

    public string? TransactionHeadName { get; set; }

    public string? VoucherNo { get; set; }

    public string PartyName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public PaymentMode PaymentMode { get; set; } // Enum instead of string

    public string? ChequeNumber { get; set; } // Nullable, used for cheque payments

    public string? TransactionId { get; set; } // For UPI, Bank Transfers, etc.

    public string Note { get; set; } = string.Empty;

    public VoucherType Type { get; set; } // Credit, Debit, Contra, etc.
}
