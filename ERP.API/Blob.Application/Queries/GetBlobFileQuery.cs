using Base.Application.DTOs.Responses;
using Base.Domain.Entities.BlobModule;
using MediatR;

namespace Blob.Application.Queries;

public class GetBlobFileQuery : IRequest<QueryRecordResponse<BlobFile>>
{
    public string FileId { get; set; } = string.Empty;
}
