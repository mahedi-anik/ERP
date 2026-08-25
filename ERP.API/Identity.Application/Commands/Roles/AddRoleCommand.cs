using Base.Application.DTOs.Responses;
using Base.Application.Validators.Interface;
using MediatR;

namespace Identity.Application.Commands.Roles;

public class AddRoleCommand : IRequest<ServiceResponse>, IHasValidOrganizationContext
{
    public string Name { get; set; } = string.Empty;

    public string OrganizationId { get; set; }

    public string[] Features { get; set; } = Array.Empty<string>();

    //public static Role Map(AddRoleCommand command, AuthenticationContext authenticationContext)
    //{
    //    return new Role()
    //    {
    //        Name = command.Name,
    //        //TimeStamp = authenticationContext.BuildCreatedByTimeStamp(),
    //        //TenantId = authenticationContext.TenantId,
    //    };
    //}
}
