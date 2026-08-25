using Base.Domain.Entities.System;
using Base.Domain.Enums;

namespace Base.Application.Repositories.Interfaces;

public interface IUploadFileRepository : IBaseRepository<FileUpload>
{
    Task<(long Count, FileUpload[] FileUploads)> GetFileUploads(
        string searchTerm,
        int pageIndex,
        int pageSize
    );

    //Task AddOrUpdateFileUpload(List<FileUpload> FileUpload);
    Task<FileUpload> CreateFileUpload(FileUpload FileUpload);
    Task<int> CreateFileUploads(List<FileUpload> uploadedFiles);
    Task<FileUpload> UpdateFileUpload(FileUpload FileUpload);
    Task<bool> BeAnExistingFileUpload(string entityId, EntityTypeEnum entityType);
}
