using Base.Application.DTOs.Responses;
using Base.Application.Validators.Interface;
using Base.Domain.Enums;
using Identity.Application.Commands.Users.Bases;
using MediatR;

namespace Identity.Application.Commands.Users;

public class AddUserCommand
    : UserBaseCommand,
        IHasValidOrganizationContext,
        IRequest<ServiceResponse>
{
    public string OrganizationId { get; set; } = string.Empty;

    public string ProfileImageUrl { get; set; } = string.Empty;

    public UserTypeEnum UserType { get; set; }

    //public string Password { get; set; } = string.Empty;

    //public string ConfirmPassword { get; set; } = string.Empty;

    //public Address[] Addresses { get; set; } = new Address[] { };

    //public string[] MetaTags { get; set; } = new string[] { };

    public string[] Roles { get; set; } = [];
}
