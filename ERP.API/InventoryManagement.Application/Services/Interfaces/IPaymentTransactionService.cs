namespace InventoryManagement.Application.Services.Interfaces;

public interface IPaymentTransactionService
{
    #region Deposit

    Task DoDepositTransaction(
        DateTime depositDate,
        List<DepositItem> depositItems,
        int? lastSequenceNumber = null
    );

    Task EditDepositTransaction(Deposit deposit);

    Task DeletePaymentTransaction(string entityId);

    #endregion

    #region Adjustment

    Task DoAdjustmentTransaction(Adjustment adjustment, int? lastSequenceNumber = null);

    Task EditAdjustmentTransaction(Adjustment adjustment);

    #endregion
}
