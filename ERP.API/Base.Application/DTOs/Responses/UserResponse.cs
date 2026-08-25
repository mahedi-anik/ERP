using Base.Domain.Enums;

namespace Base.Application.DTOs.Responses;

public class UserResponse
{
    public string Id { get; set; } = string.Empty;

    public string OrganizationId { get; set; } = string.Empty;

    public string OrganizationName { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string ProfileImageUrl { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public UserTypeEnum UserType { get; set; }

    public string MemberId { get; set; } = string.Empty;

    public string[] Roles { get; set; } = [];
}
