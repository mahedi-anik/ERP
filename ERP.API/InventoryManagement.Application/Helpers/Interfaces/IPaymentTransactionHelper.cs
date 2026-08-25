using Base.Domain.Entities.InventoryManagement;

namespace InventoryManagement.Application.Helpers.Interfaces;

public interface IPaymentTransactionHelper
{
    Task<List<PaymentTransaction>> GetPaymentTransactions(string depositId);
}
