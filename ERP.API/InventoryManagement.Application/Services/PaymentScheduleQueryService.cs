using System.Linq.Expressions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using Base.Shared.Constants;
using InventoryManagement.Application.Helpers.Interfaces;
using InventoryManagement.Application.Queries.PaymentSchedules;
using InventoryManagement.Application.Queries.PaymentSchedules.Bases;
using InventoryManagement.Application.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace InventoryManagement.Application.Services;

public class PaymentScheduleQueryService(
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository,
    IPaymentScheduleGeneratorService paymentScheduleGeneratorService,
    IOrganizationDataHelper organizationDataHelper,
    //IOrganizationalContextDataFilterService organizationalContextDataFilterHelper,
    IPaymentScheduleQueryDataFilterService paymentScheduleQueryDataFilterService
) : IPaymentScheduleQueryService
{
    #region Methods

    #region Public

    public async Task<(int count, List<PaymentSchedule> paymentSchedules)> GetDuePaymentSchedules(
        GetPaymentSchedulesBaseQuery query
    )
    {
        var organizationId = authenticationContextProvider
            .GetAuthenticationContext()
            .GetOrganizationId();

        if (organizationId == SeedDataConstants.Organization_ID_SuperOrganization)
        {
            return (0, []);
        }

        var organizations = await organizationDataHelper.GetOrganizations(
            organizationIds: [organizationId]
        );

        var organization = organizations[0];

        await GenerateScheduleIfNotExists(organization: organization, accountIds: query.AccountIds);

        var (count, schedules) = await GetPaymentSchedules(query: query);

        //Generate penalty if last payment date over.
        PaymentScheduleGeneratorService.GeneratePaymentSchedulesPenalty(
            organization: organization,
            paymentSchedules: schedules
        );

        return (count, schedules);
    }

    public async Task<(int count, List<PaymentSchedule> paymentSchedules)> GetPaymentSchedules(
        GetPaymentSchedulesBaseQuery query
    )
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        //Decide whether to include Account & Member or not.
        Func<IQueryable<PaymentSchedule>, IIncludableQueryable<PaymentSchedule, object>> includes =
            query => query.Include(r => r.Account).ThenInclude(i => i.Member);

        Expression<Func<PaymentSchedule, bool>> dataFilters = x => x.IsActive;

        dataFilters = await paymentScheduleQueryDataFilterService.BuildPaymentScheduleDataFilters(
            query: query,
            dataFilters: dataFilters
        );

        if (query is GetPaymentSchedulesQuery getPaymentSchedulesQuery)
        {
            return await genericRepository.FindManyAsync(
                specification: new MemberSubscriptionSpecification<PaymentSchedule>(
                    baseExpression: dataFilters,
                    authContext: authContext
                ),
                pageIndex: getPaymentSchedulesQuery.PageIndex,
                pageSize: getPaymentSchedulesQuery.PageSize,
                sortField: getPaymentSchedulesQuery.SortField,
                sortOrder: getPaymentSchedulesQuery.SortOrder,
                includes: includes
            );
        }
        else
        {
            return await genericRepository.FindAllAsync(
                specification: new MemberSubscriptionSpecification<PaymentSchedule>(
                    baseExpression: dataFilters,
                    authContext: authContext
                ),
                includes: includes
            );
        }
    }

    public async Task<bool> GenerateScheduleIfNotExists(
        Organization organization,
        string[] accountIds
    )
    {
        if (accountIds is null || accountIds.Length == 0)
        {
            var (_, accounts) = await GetAccounts();

            accountIds = [.. accounts.Select(x => x.Id)];
        }

        //If schedule generation mode is Auto then generate schedule if not exists.
        if (
            organization.OrganizationSetting.ScheduleGenerationMode == ScheduleGenerationMode.Auto
            && accountIds.Length != 0
        )
        {
            var generatedSchedules = await paymentScheduleGeneratorService.GeneratePaymentSchedules(
                accountIds: accountIds
            );

            return generatedSchedules.Length != 0;
        }

        return false;
    }

    #endregion

    #region Private

    private async Task<(int count, List<Account> accounts)> GetAccounts()
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        Expression<Func<Account, bool>> dataFilters = x => x.Id != null;

        //dataFilters =
        //    await organizationalContextDataFilterHelper.AddMemberOrganizationalContextDataFilter(
        //        dataFilters
        //    );

        //return await genericRepository.FindAllAsync(dataFilters, null, null);

        var (count, records) = await genericRepository.FindAllAsync(
            specification: new MemberSubscriptionSpecification<Account>(
                baseExpression: dataFilters,
                authContext: authCtx
            )
        );

        return (count, records);
    }

    #endregion

    #endregion
}
