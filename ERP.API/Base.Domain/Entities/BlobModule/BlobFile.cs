using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.BlobModule;

public class BlobFile : EntityBase
{
    public string Name { get; set; } = string.Empty;

    public string Extension { get; set; } = string.Empty;

    public string Directory { get; set; }
    //public string BucketObjectId { get; set; } = string.Empty;

    public string? FileStream { get; set; }

    public StorageTypeEnum StorageType { get; set; } = StorageTypeEnum.FileStorage;

    //public string ContentType { get; set; } = string.Empty;
}
