using System.Collections.Concurrent;
using Base.Application.Extensions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using InventoryManagement.Application.Helpers.Interfaces;
using InventoryManagement.Application.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Services;

public class PaymentScheduleGeneratorService(
    IGenericRepository genericRepository,
    IOrganizationDataHelper organizationDataFilterService,
    IDashboardDomainService dashboardDomainService
) : IPaymentScheduleGeneratorService
{
    public async Task<PaymentSchedule[]> GeneratePaymentSchedules(
        string[] accountIds,
        DateTime? upToPaymentMonth = null
    )
    {
        var (_, accounts) = await genericRepository.FindAllAsync<Account>(x =>
            accountIds.Contains(x.Id)
        );
        var organizationIds = accounts.Select(x => x.OrganizationId).Distinct().ToArray();

        var organizations = await organizationDataFilterService.GetOrganizations(organizationIds);

        // Step 1: Find the last generated schedule of the account
        var latestSchedulesPerAccount = await genericRepository
            .GetAsQueryable<PaymentSchedule>()
            .Where(p => accountIds.Contains(p.AccountId))
            .GroupBy(p => p.AccountId)
            .Select(g => g.OrderByDescending(x => x.LastPaymentDate).FirstOrDefault())
            .ToListAsync();

        ConcurrentBag<PaymentSchedule> paymentScheduleBags = [];

        var tasks = accounts.Select(async account =>
        {
            var organization = organizations.Find(f => f.Id == account.OrganizationId);

            if (
                organization.OrganizationSetting.ScheduleGenerationMode
                != ScheduleGenerationMode.Auto
            )
            {
                return;
            }

            // Step 1: Find the last generated schedule of the account
            var lastGeneratedPaymentSchedule = latestSchedulesPerAccount.Find(f =>
                f.AccountId == account.Id
            );
            //await genericRepository.FindAsync<PaymentSchedule>(
            //    predicate: x => x.AccountId == account.Id,
            //    sortField: nameof(PaymentSchedule.LastPaymentDate),
            //    sortOrder: "desc"
            //);

            DateTime startingMonth =
                lastGeneratedPaymentSchedule?.PaymentMonth.AddMonths(1)
                ?? organization.EffectiveDate;

            // Step 2: Generate Account payment schedule if not exist for 'currentMonth'
            var schedules = GeneratePaymentSchedule(
                account: account,
                organization: organization,
                fromMonth: startingMonth,
                toMonth: upToPaymentMonth
            );

            //generate penalty amount.
            GeneratePaymentSchedulesPenalty(
                organization: organization,
                paymentSchedules: schedules
            );

            // Add schedules to ConcurrentBag safely
            foreach (var schedule in schedules)
            {
                paymentScheduleBags.Add(schedule);
            }
        });

        // Ensure all tasks complete
        await Task.WhenAll(tasks);

        if (!paymentScheduleBags.IsEmpty)
        {
            // Save generated schedules
            await genericRepository.InsertRangeAsync(paymentScheduleBags);

            await dashboardDomainService.DeleteDashboard(organizationId: organizations[0].Id);
        }

        return [.. paymentScheduleBags];
    }

    public static List<PaymentSchedule> GeneratePaymentSchedule(
        Account account,
        Organization organization,
        DateTime fromMonth,
        DateTime? toMonth
    )
    {
        if (organization.EffectiveDate > fromMonth)
        {
            throw new ArgumentException(
                "The current date cannot be earlier than the organization's effective date."
            );
        }

        toMonth ??= DateTime.UtcNow;

        var totalMonths =
            ((toMonth.Value.Year - fromMonth.Year) * 12)
            + toMonth.Value.Month
            - fromMonth.Month
            + 1;

        var schedules = new List<PaymentSchedule>();

        for (int i = 0; i < totalMonths; i++)
        {
            foreach (var rule in organization.ScheduleGenerationRules)
            {
                var scheduleMonth = fromMonth.AddMonths(i).GetBeginningOfMonth();

                // Check if the current date aligns with the payment rule's purpose
                if (
                    IsValidForRule(
                        scheduleMonth: scheduleMonth,
                        purpose: rule.ScheduleType,
                        effectiveDate: organization.EffectiveDate
                    )
                )
                {
                    schedules.Add(
                        new PaymentSchedule
                        {
                            OrganizationId = organization.Id,
                            MemberId = account.MemberId,
                            AccountId = account.Id,
                            PaymentMonth = scheduleMonth,
                            ScheduleType = rule.ScheduleType,
                            Amount = rule.Amount,
                            LastPaymentDate = scheduleMonth.AddDays(rule.NumberOfDaysToPay),
                            PaymentScheduleStatus = PaymentScheduleStatus.Unpaid,
                        }
                    );
                }
            }
        }

        return schedules;
    }

    public static List<PaymentSchedule> GeneratePaymentSchedulesPenalty(
        Organization organization,
        List<PaymentSchedule> paymentSchedules
    )
    {
        foreach (var paymentSchedule in paymentSchedules)
        {
            if (
                organization.ScheduleGenerationRules.Find(f =>
                    f.ScheduleType == paymentSchedule.ScheduleType
                )
                    is OrganizationScheduleGenerationRule paymentRule
                && DateTime.UtcNow.Date > paymentSchedule.LastPaymentDate.Date
            )
            {
                if (
                    (paymentRule.PenaltyRecurrence == PenaltyRecurrence.Monthly)
                    || (
                        paymentRule.PenaltyRecurrence == PenaltyRecurrence.OneTime
                        && paymentSchedule.PenaltyAmount == 0
                    )
                )
                {
                    paymentSchedule.PenaltyAmount += paymentRule.PenaltyAmount;
                }
            }
        }

        return paymentSchedules;
    }

    private static bool IsValidForRule(
        DateTime scheduleMonth,
        ScheduleTypeEnum purpose,
        DateTime effectiveDate
    )
    {
        return purpose switch
        {
            ScheduleTypeEnum.Monthly => true,
            ScheduleTypeEnum.HalfYearly => IsHalfYearlyMatch(
                scheduleMonth: scheduleMonth,
                effectiveDate: effectiveDate
            ),
            ScheduleTypeEnum.Yearly => IsYearlyMatch(
                scheduleMonth: scheduleMonth,
                effectiveDate: effectiveDate
            ),
            _ => false,
        };
    }

    private static bool IsHalfYearlyMatch(DateTime scheduleMonth, DateTime effectiveDate)
    {
        var monthsDifference =
            ((scheduleMonth.Year - effectiveDate.Year) * 12)
            + scheduleMonth.Month
            - effectiveDate.Month
            + 1;
        return monthsDifference > 0 && monthsDifference % 6 == 0;
    }

    private static bool IsYearlyMatch(DateTime scheduleMonth, DateTime effectiveDate)
    {
        var monthsDifference =
            ((scheduleMonth.Year - effectiveDate.Year) * 12)
            + scheduleMonth.Month
            - effectiveDate.Month;
        return monthsDifference % 12 == 0;
    }
}
