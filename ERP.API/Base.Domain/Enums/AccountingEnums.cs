namespace Base.Domain.Enums;

public enum VoucherType
{
    CR = 1,
    DR = 2,
    JV = 3,
    Contra = 4,
}

public enum VoucherItemEffect
{
    Credit = 1,
    Debit = 2,
}

public enum PaymentMode
{
    Cash = 1,
    BankTransfer = 2,
    Cheque = 3,
    DemandDraft = 4,
    WireTransfer = 5,
    UPI = 6,
    CreditCard = 7,
    DebitCard = 8,
    NetBanking = 9,
    Wallet = 10,
    JournalEntry = 11,
    Barter = 12,
    EMI = 13,
}
