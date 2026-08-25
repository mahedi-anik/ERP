using Accounting.Application.DTOs.Requests;
using Base.Domain.Entities.Accounting;

namespace Accounting.Application.Services.Interfaces;

public interface IAccountingTransactionGeneratorService
{
    Task<FASTransaction[]> DoCreditVoucherTransaction(Voucher voucher);

    Task<FASTransaction[]> CreateVoucherTransaction(List<VoucherItemRequest> TransactionResponses);
}
