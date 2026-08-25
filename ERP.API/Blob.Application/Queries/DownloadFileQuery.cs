using Blob.Application.DTOs.Responses;
using MediatR;

namespace Blob.Application.Queries;

public class DownloadFileQuery : IRequest<BlobFileResponse>
{
    public string FileId { get; set; } = string.Empty;

    public string Directory { get; set; }
}
