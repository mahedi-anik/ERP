using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Identity;

public class AppFeature : EntityBase
{
    public string Name { get; set; } = string.Empty;
}
