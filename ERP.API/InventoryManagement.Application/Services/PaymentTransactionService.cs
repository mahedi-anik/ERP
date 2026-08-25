using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Enums;
using Base.Shared.Constants;
using InventoryManagement.Application.Queries.PaymentSchedules;
using InventoryManagement.Application.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace InventoryManagement.Application.Services;

public class PaymentTransactionService(
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository,
    IPaymentScheduleQueryService paymentScheduleQueryService,
    IPaymentScheduleGeneratorService paymentScheduleGeneratorService
) : IPaymentTransactionService
{
    #region Records

    public record DepositDataParam(
        string DepositId,
        string DepositItemId,
        string MemberId,
        string AccountId,
        decimal DepositAmount,
        int SequenceNumber
    );

    public record AdjustmentDataParam(
        string AdjustmentId,
        string AdjustmentItemId,
        string MemberId,
        string AccountId,
        decimal AdjustmentAmount,
        //DateTime? PaymentMonth,
        int SequenceNumber
    );

    #endregion

    #region Methods

    #region Public

    #region Deposit

    public async Task DoDepositTransaction(
        DateTime depositDate,
        List<DepositItem> depositItems,
        int? lastSequenceNumber = null
    )
    {
        var accountIds = depositItems.Select(x => x.AccountId).Distinct().ToList();

        var _dbContext = genericRepository.GetDbContext();

        //Step 1: Fetch last sequence number using MAX() instead of ORDER BY
        var sequenceNumber =
            lastSequenceNumber
            ?? (await _dbContext.PaymentTransactions.MaxAsync(pt => (int?)pt.SequenceNumber))
            ?? 1;

        //Step 2: Find out payment schedules due/overdue only.
        var (_, duePaymentSchedules) = await paymentScheduleQueryService.GetDuePaymentSchedules(
            query: new GetPaymentSchedulesQuery()
            {
                AccountIds = [.. accountIds],
                PaymentStatus = PaymentFilterStatus.DueIncludingCurrentMonth,
            }
        );

        //Step 3: Prepare Payment transactions.
        var paymentTransactions = new List<PaymentTransaction>();

        foreach (var depositItem in depositItems)
        {
            var payableSchedules = duePaymentSchedules.FindAll(f =>
                f.AccountId == depositItem.AccountId
            );

            //for due calculation, deposit amount is DepositItem.Amount
            decimal remainingAmount = PreparePaymentTransaction(
                paymentSchedules: [.. payableSchedules],
                paymentTransactions: paymentTransactions,
                depositItem: new(
                    depositItem.DepositId,
                    depositItem.Id,
                    depositItem.MemberId,
                    depositItem.AccountId,
                    depositItem.Amount,
                    sequenceNumber
                )
            );

            //for advance payment calculation, deposit amount is remaining amount.
            await DoAdvancePaymentTransaction(
                paymentTransactions: paymentTransactions,
                depositItem: new(
                    depositItem.DepositId,
                    depositItem.Id,
                    depositItem.MemberId,
                    depositItem.AccountId,
                    remainingAmount,
                    sequenceNumber
                )
            );
        }

        await genericRepository.InsertRangeAsync(paymentTransactions);
    }

    public async Task EditDepositTransaction(Deposit deposit)
    {
        var affectedAccountIds = deposit.Items.Select(x => x.AccountId).Distinct().ToList();

        // Decide whether to include PaymentSchedule or not
        Func<
            IQueryable<PaymentTransaction>,
            IIncludableQueryable<PaymentTransaction, object>
        > includes = query => query.Include(r => r.PaymentSchedule);

        // 🔹 Fetch payment transaction for this deposit.
        var (_, currentPaymentTransactions) = await genericRepository.FindAllAsync(
            f => f.ParentId == deposit.Id,
            includes: includes
        );

        var sequenceNumber =
            currentPaymentTransactions.Count > 0
                ? currentPaymentTransactions.Max(x => x.SequenceNumber)
                : (int?)null;

        (int count, List<PaymentTransaction> paymentTransactions) subsequentPaymentTransactions = (
            0,
            []
        );

        if (currentPaymentTransactions.Count > 0)
        {
            // 🔹 Fetch all the subsequent payment transaction after this deposit.
            subsequentPaymentTransactions = await genericRepository.FindAllAsync(
                f => f.SequenceNumber > sequenceNumber && affectedAccountIds.Contains(f.AccountId),
                includes: includes
            );

            var reversePaymentTransactions = new List<PaymentTransaction>();
            reversePaymentTransactions.AddRange(currentPaymentTransactions);
            reversePaymentTransactions.AddRange(subsequentPaymentTransactions.paymentTransactions);

            // 🔹 Reverse previous PaymentTransactions for this deposit
            foreach (
                var paymentTransaction in reversePaymentTransactions.OrderByDescending(x =>
                    x.SequenceNumber
                )
            )
            {
                paymentTransaction.PaymentSchedule.PaidAmount -= paymentTransaction.Amount;
                paymentTransaction.PaymentSchedule.SetPaymentScheduleStatus();
            }

            genericRepository.RemoveRange(reversePaymentTransactions);
            await genericRepository.SaveChangesAsync();
        }

        // Reprocess the updated deposit
        await DoDepositTransaction(
            depositDate: deposit.DepositDate,
            depositItems: [.. deposit.Items],
            lastSequenceNumber: sequenceNumber
        );

        if (sequenceNumber > 0)
        {
            //// refetch updated subsequent payment transactions
            subsequentPaymentTransactions = await genericRepository.FindAllAsync(
                f => f.SequenceNumber > sequenceNumber && affectedAccountIds.Contains(f.AccountId),
                includes: includes
            );

            // 🔹 Validate & adjust subsequent deposits
            await ReDoDepositTransaction(
                reversedPaymentTransactions: subsequentPaymentTransactions.paymentTransactions
            );
        }
    }

    public async Task ReDoDepositTransaction(List<PaymentTransaction> reversedPaymentTransactions)
    {
        var accountIds = reversedPaymentTransactions.Select(x => x.AccountId).Distinct().ToList();
        if (accountIds.Count == 0)
            return;

        //Step 1: Find out the due/overdue payment schedules.
        var (_, duePaymentSchedules) = await paymentScheduleQueryService.GetDuePaymentSchedules(
            query: new GetPaymentSchedulesQuery()
            {
                AccountIds = [.. accountIds],
                PaymentStatus = PaymentFilterStatus.DueIncludingCurrentMonth,
            }
        );

        //Step 2: Prepare Payment transactions.
        var paymentTransactions = new List<PaymentTransaction>();

        foreach (var paymentTransaction in reversedPaymentTransactions)
        {
            var payableSchedules = duePaymentSchedules.FindAll(f =>
                f.AccountId == paymentTransaction.AccountId
            );

            //for due calculation, deposit amount is DepositItem.Amount
            decimal remainingAmount = PreparePaymentTransaction(
                paymentSchedules: [.. payableSchedules],
                paymentTransactions: paymentTransactions,
                depositItem: new(
                    paymentTransaction.ParentId,
                    paymentTransaction.ItemId,
                    paymentTransaction.MemberId,
                    paymentTransaction.AccountId,
                    paymentTransaction.Amount,
                    paymentTransaction.SequenceNumber
                )
            );

            //for advance payment calculation, deposit amount is remaining amount.
            await DoAdvancePaymentTransaction(
                paymentTransactions: paymentTransactions,
                depositItem: new(
                    paymentTransaction.ParentId,
                    paymentTransaction.ItemId,
                    paymentTransaction.MemberId,
                    paymentTransaction.AccountId,
                    remainingAmount,
                    paymentTransaction.SequenceNumber
                )
            );
        }

        await genericRepository.InsertRangeAsync(paymentTransactions);
    }

    public async Task DeletePaymentTransaction(string entityId)
    {
        // Include Payment schedule.
        Func<
            IQueryable<PaymentTransaction>,
            IIncludableQueryable<PaymentTransaction, object>
        > includes = query => query.Include(r => r.PaymentSchedule);

        // Step: 1 Fetch payment transaction for this deposit.
        var (_, existingPaymentTransactions) = await genericRepository.FindAllAsync(
            f => f.ParentId == entityId,
            includes: includes
        );

        if (existingPaymentTransactions.Count == 0)
            return;

        var affectedAccountIds = existingPaymentTransactions
            .Select(x => x.AccountId)
            .Distinct()
            .ToList();

        var sequenceNumber = existingPaymentTransactions.Max(x => x.SequenceNumber);

        // 🔹 Fetch all the subsequent payment transaction after this deposit.
        var (_, subsequentPaymentTransactions) = await genericRepository.FindAllAsync(
            f => f.SequenceNumber > sequenceNumber && affectedAccountIds.Contains(f.AccountId),
            includes: includes
        );

        var reversePaymentTransactions = new List<PaymentTransaction>();
        reversePaymentTransactions.AddRange(existingPaymentTransactions);
        reversePaymentTransactions.AddRange(subsequentPaymentTransactions);

        // 🔹 Reverse previous PaymentTransactions for this deposit
        foreach (
            var subsequentDeposit in reversePaymentTransactions
                .Where(x => x.PaymentSchedule is not null)
                .OrderByDescending(x => x.SequenceNumber)
        )
        {
            subsequentDeposit.PaymentSchedule.PaidAmount -= subsequentDeposit.Amount;
            subsequentDeposit.PaymentSchedule.SetPaymentScheduleStatus();
        }

        genericRepository.RemoveRange(existingPaymentTransactions);

        await genericRepository.SaveChangesAsync();

        // 🔹 Re-Fetch all the subsequent payment transaction after this deposit.
        (_, subsequentPaymentTransactions) = await genericRepository.FindAllAsync(
            f => f.SequenceNumber > sequenceNumber && affectedAccountIds.Contains(f.AccountId),
            includes: includes
        );

        await ReDoDepositTransaction(subsequentPaymentTransactions);
    }

    #endregion

    #region Adjustment

    //Step 1: Fetch last sequence number using MAX() instead of ORDER BY.
    //Step 2: Prepare Payment transactions.
    public async Task DoAdjustmentTransaction(Adjustment adjustment, int? lastSequenceNumber = null)
    {
        //Step 1: Fetch last sequence number using MAX() instead of ORDER BY
        var _dbContext = genericRepository.GetDbContext();

        var sequenceNumber =
            lastSequenceNumber
            ?? (await _dbContext.PaymentTransactions.MaxAsync(pt => (int?)pt.SequenceNumber))
            ?? 1;

        //Step 2: Prepare Payment transactions.
        var paymentTransactions = new List<PaymentTransaction>();
        foreach (var adjustmentItem in adjustment.Items)
        {
            PreparePaymentTransactionForAdjustment(
                adjustmentDataParam: new(
                    adjustmentItem.AdjustmentId,
                    adjustmentItem.Id,
                    adjustmentItem.MemberId,
                    adjustmentItem.AccountId,
                    adjustmentItem.Amount,
                    //adjustment.PaymentMonth,
                    sequenceNumber
                ),
                paymentTransactions: paymentTransactions,
                adjustmentType: adjustment.AdjustmentType
            );
        }

        await genericRepository.InsertRangeAsync(paymentTransactions);
    }

    public async Task EditAdjustmentTransaction(Adjustment adjustment)
    {
        // Decide whether to include PaymentSchedule or not
        Func<
            IQueryable<PaymentTransaction>,
            IIncludableQueryable<PaymentTransaction, object>
        > includes = query => query.Include(r => r.PaymentSchedule);

        // 🔹 Fetch payment transaction for this deposit.
        var (_, currentPaymentTransactions) =
            await genericRepository.FindAllAsync<PaymentTransaction>(
                dataFilters: f => f.ParentId == adjustment.Id,
                includes: includes
            );

        var sequenceNumber =
            currentPaymentTransactions.Count > 0
                ? currentPaymentTransactions.Max(x => x.SequenceNumber)
                : (int?)null;

        if (currentPaymentTransactions.Count > 0)
        {
            genericRepository.RemoveRange(currentPaymentTransactions);
            await genericRepository.SaveChangesAsync();
        }

        // 🔹 Reprocess the updated deposit
        await DoAdjustmentTransaction(adjustment: adjustment, lastSequenceNumber: sequenceNumber);
    }

    #endregion

    #endregion

    #region Private

    private static void PreparePaymentTransactionForAdjustment(
        AdjustmentDataParam adjustmentDataParam,
        List<PaymentTransaction> paymentTransactions,
        AdjustmentType adjustmentType
    )
    {
        if (adjustmentType == AdjustmentType.Penalty)
        {
            //penalty transaction.
            var paymentTransaction = new PaymentTransaction()
            {
                ParentId = adjustmentDataParam.AdjustmentId,
                ItemId = adjustmentDataParam.AdjustmentItemId,
                MemberId = adjustmentDataParam.MemberId,
                AccountId = adjustmentDataParam.AccountId,
                Amount = adjustmentDataParam.AdjustmentAmount,
                SequenceNumber = adjustmentDataParam.SequenceNumber,
                TransactionHeadId = SeedDataConstants.TransactionHeadId_CustomerLateFee,
                TransactionType = TransactionType.Adjustment,
                TranSide = TranSide.Credit,
                AdjustmentType = adjustmentType,
                //PaymentMonth = adjustmentDataParam.PaymentMonth,
            };

            paymentTransactions.Add(paymentTransaction);
        }
        else
        {
            //calculate monthly payment.
            var paymentTransaction = new PaymentTransaction()
            {
                ParentId = adjustmentDataParam.AdjustmentId,
                ItemId = adjustmentDataParam.AdjustmentItemId,
                MemberId = adjustmentDataParam.MemberId,
                AccountId = adjustmentDataParam.AccountId,
                Amount = adjustmentDataParam.AdjustmentAmount,
                SequenceNumber = adjustmentDataParam.SequenceNumber,
                TransactionHeadId = SeedDataConstants.TransactionHeadId_CustomerFundDeposit,
                TransactionType = TransactionType.Adjustment,
                TranSide = TranSide.Credit,
                AdjustmentType = adjustmentType,
                //PaymentMonth = adjustmentDataParam.PaymentMonth,
            };
            paymentTransactions.Add(paymentTransaction);
        }
    }

    private decimal PreparePaymentTransaction(
        PaymentSchedule[] paymentSchedules,
        List<PaymentTransaction> paymentTransactions,
        DepositDataParam depositItem
    )
    {
        decimal remainingDepositAmount = depositItem.DepositAmount;

        foreach (var duePaymentSchedule in paymentSchedules.OrderBy(o => o.PaymentMonth))
        {
            if (remainingDepositAmount > 0)
            {
                //calculate monthly payment.
                remainingDepositAmount = CalculateMonthlyPaymentTransaction(
                    paymentTransactions: paymentTransactions,
                    depositItem: new(
                        depositItem.DepositId,
                        depositItem.DepositItemId,
                        depositItem.MemberId,
                        depositItem.AccountId,
                        remainingDepositAmount,
                        depositItem.SequenceNumber
                    ),
                    duePaymentSchedule: duePaymentSchedule
                );

                //calculate penalty.
                remainingDepositAmount = CalculateMonthlyPenaltyTransaction(
                    paymentTransactions: paymentTransactions,
                    depositItem: new(
                        depositItem.DepositId,
                        depositItem.DepositItemId,
                        depositItem.MemberId,
                        depositItem.AccountId,
                        remainingDepositAmount,
                        depositItem.SequenceNumber
                    ),
                    paymentSchedule: duePaymentSchedule
                );

                duePaymentSchedule.SetPaymentScheduleStatus();
            }
            else
            {
                break;
            }
        }

        return remainingDepositAmount;
    }

    private decimal CalculateMonthlyPaymentTransaction(
        List<PaymentTransaction> paymentTransactions,
        DepositDataParam depositItem,
        PaymentSchedule duePaymentSchedule
    )
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        if (duePaymentSchedule.RemainingAmountWithoutPenalty <= 0)
            return depositItem.DepositAmount;

        //monthly scheduled transaction.
        var paymentTransaction = new PaymentTransaction()
        {
            OrganizationId = authContext.GetOrganizationId(),
            ParentId = depositItem.DepositId,
            ItemId = depositItem.DepositItemId,
            MemberId = depositItem.MemberId,
            AccountId = depositItem.AccountId,
            PaymentScheduleId = duePaymentSchedule.Id,
            Amount =
                depositItem.DepositAmount >= duePaymentSchedule.RemainingAmountWithoutPenalty
                    ? duePaymentSchedule.RemainingAmountWithoutPenalty
                    : depositItem.DepositAmount,
            TransactionHeadId = SeedDataConstants.TransactionHeadId_CustomerFundDeposit,
            SequenceNumber = depositItem.SequenceNumber,
            TransactionType = TransactionType.Deposit,
            TranSide = TranSide.Credit,
        };
        paymentTransactions.Add(paymentTransaction);

        //update payment schedule status & deposit amount.
        duePaymentSchedule.PaidAmount += paymentTransaction.Amount;

        var remainingDepositAmount = depositItem.DepositAmount - paymentTransaction.Amount;

        return remainingDepositAmount;
    }

    private static decimal CalculateMonthlyPenaltyTransaction(
        List<PaymentTransaction> paymentTransactions,
        DepositDataParam depositItem,
        PaymentSchedule paymentSchedule
    )
    {
        if (paymentSchedule.TotalRemainingAmount == 0 && paymentSchedule.PenaltyAmount == 0)
        {
            return depositItem.DepositAmount;
        }

        //penalty transaction.
        var paymentTransaction = new PaymentTransaction()
        {
            ParentId = depositItem.DepositId,
            ItemId = depositItem.DepositItemId,
            MemberId = depositItem.MemberId,
            AccountId = depositItem.AccountId,
            PaymentScheduleId = paymentSchedule.Id,
            Amount =
                depositItem.DepositAmount >= paymentSchedule.TotalRemainingAmount
                    ? paymentSchedule.TotalRemainingAmount
                    : depositItem.DepositAmount,
            TransactionHeadId = SeedDataConstants.TransactionHeadId_CustomerLateFee,
            SequenceNumber = depositItem.SequenceNumber,
            TransactionType = TransactionType.Deposit,
            TranSide = TranSide.Credit,
        };

        paymentTransactions.Add(paymentTransaction);

        //update payment schedule status & deposit amount.
        paymentSchedule.PaidAmount += paymentTransaction.Amount;

        var remainingDepositAmount = depositItem.DepositAmount - paymentTransaction.Amount;
        return remainingDepositAmount;
    }

    private async Task DoAdvancePaymentTransaction(
        List<PaymentTransaction> paymentTransactions,
        DepositDataParam depositItem
    )
    {
        //if remaining deposit amount > 0, that means user has given advance payment. We will calculate 12 months advance payment.
        if (depositItem.DepositAmount > 0)
        {
            var futurePaymentSchedules =
                await paymentScheduleGeneratorService.GeneratePaymentSchedules(
                    accountIds: [depositItem.AccountId],
                    uptoPaymentMonth: DateTime.UtcNow.AddMonths(12)
                );

            PreparePaymentTransaction(
                paymentSchedules: futurePaymentSchedules,
                paymentTransactions: paymentTransactions,
                depositItem: depositItem
            );
        }
    }

    #endregion

    #endregion
}
