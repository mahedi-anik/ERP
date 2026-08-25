using Accounting.Application.DTOs.Requests;
using Accounting.Application.Repositories.Interfaces;
using Accounting.Application.Services.Interfaces;
using AutoMapper;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;

namespace Accounting.Application.Services;

public class AccountingTransactionGeneratorService(
    IMapper mapper,
    IIDGenerationService idGenerationService,
    ICRRepository repository,
    IGenericRepository genericRepository
) : IAccountingTransactionGeneratorService
{
    public async Task<FASTransaction[]> DoCreditVoucherTransaction(Voucher voucher)
    {
        var (_, existingTransactions) = await genericRepository.FindAllAsync<FASTransaction>(
            dataFilters: t =>
                t.EntityId == voucher.Id && t.VoucherType == Base.Domain.Enums.VoucherType.CR
        );

        if (existingTransactions.Count != 0)
        {
            genericRepository.RemoveRange(existingTransactions);
        }

        // Create DR transaction (one entry with total DR amount)
        var drTransaction = new FASTransaction()
        {
            EntityId = voucher.Id,
            VoucherNo = voucher.VoucherNo,
            TransactionType = TransactionType.CreditVoucher,
            TransactionHeadId = voucher.PaymentTypeId,
            TransactionDate = voucher.Date,
            CR = 0,
            DR = voucher.Items.Sum(s => s.CRAmount),
            Note = "Total Debit for CR vouchers",
            PaymentTypeId = voucher.PaymentTypeId,
            VoucherType = Base.Domain.Enums.VoucherType.CR,
            // Effect: VoucherItemEffect.Debit
        };

        var transactions = voucher
            .Items.Select(x => new FASTransaction
            {
                EntityId = voucher.Id,
                VoucherNo = voucher.VoucherNo,
                TransactionType = TransactionType.CreditVoucher,
                TransactionHeadId = x.TransactionHeadId,
                TransactionDate = voucher.Date,
                CR = x.CRAmount,
                DR = x.DRAmount,
                Note = x.Note,
                PaymentTypeId = voucher.PaymentTypeId,
                VoucherType = Base.Domain.Enums.VoucherType.CR,
            })
            .Append(drTransaction);

        await genericRepository.InsertRangeAsync(transactions);

        return [.. transactions];
    }

    public async Task<FASTransaction[]> CreateVoucherTransaction(
        List<VoucherItemRequest> TransactionResponses
    )
    {
        var transactions = mapper.Map<List<FASTransaction>>(TransactionResponses);

        var currentDate = DateTime.Now;
        string voucherNo = string.Empty;
        bool isNewTransaction = transactions.Any(t => string.IsNullOrEmpty(t.Id));
        if (isNewTransaction)
        {
            voucherNo = await idGenerationService.GenerateIDAsync(
                ModuleTypeEnum.Transaction_PaymentTransaction,
                currentDate.Year,
                currentDate.Month,
                currentDate,
                false
            );
        }

        foreach (var transaction in transactions)
        {
            if (string.IsNullOrEmpty(transaction.Id))
            {
                transaction.Id = Guid.NewGuid().ToString();
                transaction.VoucherNo = voucherNo;
            }
            else
            {
                var existingTransaction = await repository.FindAsync(transaction.Id);
                if (existingTransaction != null)
                {
                    transaction.VoucherNo = existingTransaction.VoucherNo;
                }
            }
        }

        await genericRepository.InsertRangeAsync(transactions);

        return [.. transactions];
    }
}
