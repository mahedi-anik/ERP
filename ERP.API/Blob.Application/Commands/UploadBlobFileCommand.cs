using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Blob.Application.Commands;

public class UploadBlobFileCommand : IRequest<ServiceResponse>
{
    public IFormFile FormFile { get; set; } = null;

    public FileSubDirectoryTypeEnum FileSubDirectoryType { get; set; }

    public StorageTypeEnum StorageType { get; set; }
}
