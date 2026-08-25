using Base.Domain.Enums;

namespace Base.Application.Commands;

public class GenericFileUploadBaseCommand
{
    public string EntityId { get; set; }

    public EntityTypeEnum EntityType { get; set; }

    public string FileName { get; set; }

    public string FileType { get; set; }

    public string FileStream { get; set; }
}
