using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Transactions;

public class TransactionSetting
{
    public TransactionType TransactionType { get; set; }
}

public class TransactionSettingItem
{
    public int TransactionSettingId { get; set; }

    public TransactionSetting TransactionSetting { get; set; }

    public TranSide TranSide { get; set; }

    public int TransactionHeadId { get; set; }

    public TransactionHead TransactionHead { get; set; }
}
