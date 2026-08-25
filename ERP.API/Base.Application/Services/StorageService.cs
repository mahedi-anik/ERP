using System.Data;
using System.Text;
using Base.Application.Extensions;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.BlobModule;
using Base.Domain.Entities.System;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Enums;
using Microsoft.Extensions.Options;

namespace Base.Application.Services;

public class StorageService(IOptions<AppSettings> appSettings, IBaseRepository<BlobFile> repository)
    : IStorageService
{
    private string baseFileDirectory = appSettings.Value.BaseFileDrive;
    public string BaseFileDirectory
    {
        get => baseFileDirectory;
        set => baseFileDirectory = value;
    }

    public string GetFilePath(BlobFile file)
    {
        var filePath = new StringBuilder(file.Id + "_" + file.Name);

        var directory = new StringBuilder();

        if (!string.IsNullOrEmpty(file.Directory))
        {
            directory.Append(string.Format(@"{0}\{1}", BaseFileDirectory, file.Directory));
        }
        else
        {
            directory.Append(BaseFileDirectory);
        }

        if (!Directory.Exists(directory.ToString()))
            Directory.CreateDirectory(directory.ToString());

        filePath.Insert(0, string.Format(@"{0}\", directory.ToString()));
        return filePath.ToString();
    }

    public async Task<BlobFile> GetBlobFile(string fileId)
    {
        var blobFile = await repository.FindAsync(fileId);

        return blobFile;
    }

    public bool FileExists(string filePath)
    {
        filePath = string.Format(@"{0}\{1}", BaseFileDirectory, filePath);
        return File.Exists(filePath);
    }

    public async Task<(BlobFile file, string fileStream)> GetFileStream(string fileId)
    {
        var blobFile = await repository.FindAsync(f => f.Id == fileId);
        string fileStream = null;
        if (blobFile is not null)
        {
            fileStream = blobFile.FileStream;

            if (blobFile.StorageType == StorageTypeEnum.FileStorage)
            {
                string filePath = GetFilePath(blobFile); // string.Format(@"{0}\{1}\{2}", BaseFileDirectory, blobFile.Directory, blobFile.Name);
                if (File.Exists(filePath))
                {
                    var bytes = File.ReadAllBytes(filePath);
                    fileStream = Convert.ToBase64String(bytes);
                }
            }
        }
        return (blobFile, fileStream);
    }

    public async Task SaveFiles(List<BlobFile> files)
    {
        foreach (var file in files)
            await SaveFile(file);
    }

    public async Task<BlobFile> SaveFile(BlobFile blobFile)
    {
        var existingBlobFile = await repository.FindAsync(blobFile.Id);

        if (blobFile.StorageType == StorageTypeEnum.FileStorage)
        {
            await this.SaveFileToDisk(file: blobFile, previousInstance: existingBlobFile);
            blobFile.FileStream = null;
        }

        if (existingBlobFile is null)
        {
            await repository.InsertAsync(blobFile);
        }
        else
        {
            ClassExtensions.MapProperties(
                source: blobFile,
                destination: existingBlobFile,
                excludedProperties: [nameof(BlobFile.Id)]
            );

            await repository.UpdateAsync(existingBlobFile);
        }

        return blobFile;
    }

    private async Task SaveFileToDisk(BlobFile file, BlobFile? previousInstance = null)
    {
        if (string.IsNullOrEmpty(BaseFileDirectory))
            throw new DataException("Invalid file location");

        if (previousInstance is not null)
            SoftDeleteFile(previousInstance);

        //file.Name = file.Id + "_" + file.Name;

        var filePath = GetFilePath(file);

        var bytes = Convert.FromBase64String(file.FileStream);
        await File.WriteAllBytesAsync(filePath.ToString(), bytes);
    }

    public bool DeleteFile(BlobFile file)
    {
        if (string.IsNullOrEmpty(BaseFileDirectory))
            throw new DataException("Invalid file location.");

        if (file.StorageType == StorageTypeEnum.FileStorage)
        {
            file.Name = file.Id + "_" + file.Name;

            string filePath = GetFilePath(file);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
        }
        return true;
    }

    public async Task<bool> SoftDeleteFile(string fileId)
    {
        if (string.IsNullOrEmpty(BaseFileDirectory))
            throw new DataException("Invalid file location.");

        var file = await repository.FindAsync(fileId);

        if (file is not null)
            return SoftDeleteFile(file);

        return false;
    }

    public bool SoftDeleteFile(BlobFile file)
    {
        if (string.IsNullOrEmpty(BaseFileDirectory))
            throw new DataException("Invalid file location.");

        if (file.StorageType == StorageTypeEnum.FileStorage)
        {
            string filePath = GetFilePath(file);

            if (File.Exists(filePath))
            {
                File.Move(filePath, filePath + "_ToBeDeleted", true);
                return true;
            }
        }
        return true;
    }

    public bool SoftDeleteRevert(BlobFile file)
    {
        if (string.IsNullOrEmpty(BaseFileDirectory))
            throw new DataException("Invalid file location.");

        if (file.StorageType == StorageTypeEnum.FileStorage)
        {
            string filePath = GetFilePath(file);

            if (File.Exists(filePath))
            {
                File.Move(filePath, filePath.Replace("_ToBeDeleted", ""), true);
                return true;
            }
        }
        return true;
    }

    public async Task<bool> BeAnExistingBlobFile(string fileId)
    {
        return await repository.ExistAsync(f => f.Id == fileId);
    }
}
