using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.Helpers.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace InventoryManagement.Application.Helpers;

public class PaymentTransactionHelper(IGenericRepository genericRepository)
    : IPaymentTransactionHelper
{
    public async Task<List<PaymentTransaction>> GetPaymentTransactions(string depositId)
    {
        Func<
            IQueryable<PaymentTransaction>,
            IIncludableQueryable<PaymentTransaction, object>
        > includes = query => query.Include(r => r.TransactionHead);

        var (_, paymentTransactions) = await genericRepository.FindAllAsync(
            f => f.ParentId == depositId,
            includes: includes
        );

        return paymentTransactions;
    }
}
