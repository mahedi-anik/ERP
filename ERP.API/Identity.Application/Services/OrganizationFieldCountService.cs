using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.MasterData;
using Base.Shared.Constants;
using Identity.Application.Services.Interfaces;

namespace Identity.Application.Services;

public class OrganizationFieldCountService(IGenericRepository genericRepository)
    : IOrganizationFieldCountService
{
    public async Task<FieldCount[]> PrepareFieldCounts(string organizationId)
    {
        // count the number of Users for the organization
        var Count = await genericRepository.CountAsync<AppUser>(x =>
            x.OrganizationId == organizationId
            && !x
                .UserRoles.Where(ur => ur.UserId == x.Id)
                .Select(ur => ur.RoleId)
                .Contains(BuiltInRoles.SuperAdmin)
        );

        var usersCount = Count;

        //// count the number of Members.
        //var membersCount = await genericRepository.CountAsync<Member>(x =>
        //    x.OrganizationId == organizationId
        //);

        //// count the number of Accounts.
        //var accountsCount = await genericRepository.CountAsync<Account>(x =>
        //    x.OrganizationId == organizationId
        //);

        var subscriptionCounts = new FieldCount[]
        {
            new("USERS", usersCount),
            //new("MEMBERS", membersCount),
            //new("ACCOUNTS", accountsCount),
        };

        return subscriptionCounts;
    }
}
