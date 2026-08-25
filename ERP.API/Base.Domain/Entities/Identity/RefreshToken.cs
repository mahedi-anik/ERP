using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Identity;

public class RefreshToken : EntityBase
{
    public string UserId { get; set; }

    public string Jwt { get; set; } = string.Empty;
}
