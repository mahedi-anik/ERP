using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Domain.Entities.BlobModule;
using Base.Shared.Constants;
using Blob.Application.Commands;
using Blob.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blob.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class StorageController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor) : ControllerBase
{

    #region Ctor

    #endregion

    #region Methods

    [HttpGet(EndpointRoutes.Action_GetFile)]
    public async Task<QueryRecordResponse<BlobFile>> GetBlobFiles([FromQuery] GetBlobFileQuery query)
    {
        return await mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_UploadFile)]
    public async Task<ServiceResponse> UploadFile(IFormFile file)
    {
        return await mediator.Send(new UploadBlobFileCommand() { FormFile = file });
    }

    [HttpGet(EndpointRoutes.Action_DownloadFile)]
    public async Task<IActionResult> DownloadFile([FromQuery] DownloadFileQuery query)
    {
        var blobFileResponse = await mediator.Send(query);
        //if (blobFileResponse is not null && blobFileResponse.IsSuccess && blobFileResponse.Result?.FileBytes is not null) // && blobFileResponse.Result.ContentType is not null)
        //{
        //    return File(blobFileResponse.Result.FileBytes, blobFileResponse.Result.FileName.GetContentType(), blobFileResponse.Result.FileName);
        //}
        //return BadRequest();
        return File(blobFileResponse.Bytes, blobFileResponse.Name.GetContentType());
    }

    #endregion
}
