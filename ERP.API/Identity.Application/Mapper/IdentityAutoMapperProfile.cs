using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Domain.Entities.Identity;
using Base.Shared.Utilities;
using Identity.Application.Commands.Roles;
using Identity.Application.Commands.Users;
using Identity.Application.DTOs.Responses;
using Microsoft.AspNetCore.Identity;

namespace Identity.Application.Mapper;

public class IdentityAutoMapperProfile : Profile
{
    public IdentityAutoMapperProfile()
    {
        CreateMap<Organization, OrganizationResponse>();
        CreateMap<Organization, EntityMinimalResponse>();
        CreateMap<OrganizationSetting, OrganizationSettingResponse>();
        CreateMap<OrganizationScheduleGenerationRule, ScheduleGenerationRuleResponse>();

        CreateMap<AppUser, EntityMinimalResponse>();
        CreateMap<AppUser, UserResponse>()
            .ForMember(
                dest => dest.Roles,
                opt =>
                    opt.MapFrom(src =>
                        src.UserRoles.Where(x => x.Role != null).Select(y => y.Role.Name).ToArray()
                    )
            )
            .ForMember(
                dest => dest.OrganizationName,
                opt =>
                    opt.MapFrom(src =>
                        src.Organization != null ? src.Organization.Name : string.Empty
                    )
            );

        CreateMap<AddUserCommand, AppUser>()
            //.ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => $"{src.FirstName}{!string.IsNullOrEmpty(src.LastName) ? $" {src.LastName}" : }"))
            .ForMember(
                dest => dest.NormalizedEmail,
                opt =>
                    opt.MapFrom(src =>
                        new UpperInvariantLookupNormalizer().NormalizeEmail(src.Email)
                    )
            )
            //.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
            .ForMember(
                dest => dest.NormalizedUserName,
                opt =>
                    opt.MapFrom(src =>
                        new UpperInvariantLookupNormalizer().NormalizeEmail(src.UserName)
                    )
            );

        CreateMap<UpdateUserCommand, AppUser>()
            //.ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => $"{src.FirstName}{!string.IsNullOrEmpty(src.LastName) ? $" {src.LastName}" : }"))
            .ForMember(
                dest => dest.NormalizedEmail,
                opt =>
                    opt.MapFrom(src =>
                        new UpperInvariantLookupNormalizer().NormalizeEmail(src.Email)
                    )
            )
            //.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
            .ForMember(
                dest => dest.NormalizedUserName,
                opt =>
                    opt.MapFrom(src =>
                        new UpperInvariantLookupNormalizer().NormalizeEmail(src.UserName)
                    )
            );

        CreateMap<UpdateLoggedInUserCommand, AppUser>()
            //.ForMember(
            //    dest => dest.DisplayName,
            //    opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}")
            //)
            .ForMember(dest => dest.UserName, opt => opt.Ignore())
            .ForMember(dest => dest.NormalizedUserName, opt => opt.Ignore());

        CreateMap<AppRole, RoleResponse>()
            .ForMember(
                dest => dest.Features,
                opt =>
                    opt.MapFrom(src =>
                        src.FeatureRoleMaps != null
                            ? src.FeatureRoleMaps.Select(x => x.FeatureId).ToArray()
                            : Array.Empty<string>()
                    )
            )
            .ForMember(
                dest => dest.OrganizationName,
                opt =>
                    opt.MapFrom(src =>
                        src.Organization != null ? src.Organization.Name : string.Empty
                    )
            );
        CreateMap<AppRole, EntityMinimalResponse>();
        CreateMap<AddRoleCommand, AppRole>()
            .ForMember(
                dest => dest.NormalizedName,
                opt =>
                    opt.MapFrom(src =>
                        new UpperInvariantLookupNormalizer().NormalizeEmail(
                            RoleUtility.GetOrganizationRoleName(src.Name, src.OrganizationId)
                        )
                    )
            );
        CreateMap<UpdateRoleCommand, AppRole>();

        CreateMap<FeatureRoleMap, FeatureRoleMapResponse>();
    }
}
