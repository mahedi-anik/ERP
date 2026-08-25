using System.Linq.Expressions;
using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.System;
using Base.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.Repositories;

public class UploadFileRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<FileUpload>(dbContext), IUploadFileRepository
{
    #region Ctor
    #endregion

    #region Methods

    public async Task<bool> BeAnExistingFileUpload(string entityId, EntityTypeEnum entityType)
    {
        return await applicationDbContext.FileUploads.AnyAsync(x =>
            x.EntityId == entityId && x.EntityType == entityType
        );
    }

    //public async Task AddOrUpdateFileUpload(List<FileUpload> FileUpload)
    //{
    //    var authCtx = _authenticationContextProvider.GetAuthenticationContext();
    //    foreach (var background in FileUpload)
    //    {
    //        if (background.Id > 0)
    //            await UpdateAsync(background);
    //        else
    //            await InsertAsync(background);
    //    }
    //}

    public async Task<FileUpload> CreateFileUpload(FileUpload FileUpload)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        await InsertAsync(FileUpload);
        return FileUpload;
    }

    public async Task<int> CreateFileUploads(List<FileUpload> uploadedFiles)
    {
        //var authCtx = authenticationContextProvider.GetAuthenticationContext();
        //foreach (var item in uploadedFiles)
        //{
        //    item.CreatedBy = authCtx.User.Id;
        //}

        return await InsertRangeAsync(uploadedFiles);
    }

    public async Task<(long Count, FileUpload[] FileUploads)> GetFileUploads(
        string searchTerm,
        int pageIndex,
        int pageSize
    )
    {
        Expression<Func<FileUpload, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.FileName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var FileUploads = await FilterAsync(filter, pageIndex, pageSize);

        return (count, FileUploads is not null ? FileUploads.ToArray() : Array.Empty<FileUpload>());
    }

    public async Task<FileUpload> UpdateFileUpload(FileUpload FileUpload)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var FileUploadEntity = await applicationDbContext.FileUploads.FirstOrDefaultAsync(a =>
            a.Id == FileUpload.Id
        );
        //TODO::
        //if (FileUploadEntity != null)
        //{
        //    FileUploadEntity.UniqueId = FileUpload.UniqueId;
        //    FileUploadEntity.Exam = FileUpload.Exam;
        //    FileUploadEntity.RollNo = FileUpload.RollNo;
        //    FileUploadEntity.RegistrationNo = FileUpload.RegistrationNo;
        //    FileUploadEntity.CGPA = FileUpload.CGPA;
        //    FileUploadEntity.Year = FileUpload.Year;
        //    FileUploadEntity.Group = FileUpload.Group;
        //    FileUploadEntity.Board = FileUpload.Board;
        //    FileUploadEntity.Institution = FileUpload.Institution;
        //    FileUploadEntity.Remarks = FileUpload.Remarks;
        //    FileUploadEntity.ModifiedDate = DateTime.UtcNow;
        //    FileUploadEntity.ModifiedBy = authCtx.User?.Id;

        //    await UpdateAsync(FileUploadEntity);
        //    return FileUploadEntity;
        //}
        return null;
    }
    #endregion
}
