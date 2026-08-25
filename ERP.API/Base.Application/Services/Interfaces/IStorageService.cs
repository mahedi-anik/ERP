using Base.Domain.Entities.BlobModule;

namespace Base.Application.Services.Interfaces;

public interface IStorageService
{
    string GetFilePath(BlobFile file);

    Task<BlobFile> GetBlobFile(string fileId);

    bool FileExists(string filePath);

    Task SaveFiles(List<BlobFile> files);

    Task<BlobFile> SaveFile(BlobFile blobFile);

    bool DeleteFile(BlobFile file);

    Task<bool> SoftDeleteFile(string fileId);

    bool SoftDeleteFile(BlobFile file);

    bool SoftDeleteRevert(BlobFile file);

    Task<bool> BeAnExistingBlobFile(string fileId);

    Task<(BlobFile file, string fileStream)> GetFileStream(string fileId);
}
