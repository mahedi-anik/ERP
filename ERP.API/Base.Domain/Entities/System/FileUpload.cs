using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.System;

public class FileUpload : AuditableEntityBase
{
    public string EntityId { get; set; }

    public EntityTypeEnum EntityType { get; set; }

    public string FileName { get; set; }

    public string FileType { get; set; }

    public string FileStream { get; set; }
}
