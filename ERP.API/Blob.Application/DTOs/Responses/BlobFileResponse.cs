using Base.Domain.Entities.BlobModule;

namespace Blob.Application.DTOs.Responses;

public class BlobFileResponse : BlobFile
{
    public byte[] Bytes { get; set; } = new byte[] { };

    public static BlobFileResponse Map(BlobFile blobFile)
    {
        return new BlobFileResponse()
        {
            Id = blobFile.Id,
            Name = blobFile.Name,
            Extension = blobFile.Extension,
            //TimeStamp = blobFile.TimeStamp,
            //BucketObjectId = blobFile.BucketObjectId,
            //ContentType = blobFile.ContentType,
            Bytes = Convert.FromBase64String(blobFile.FileStream),
        };
    }
}
