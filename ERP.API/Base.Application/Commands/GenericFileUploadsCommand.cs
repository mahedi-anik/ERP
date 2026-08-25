using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using MediatR;

namespace Base.Application.Commands;

public class GenericFileUploadsCommand : IRequest<ServiceResponse>
{
    public string EntityId { get; set; }

    public EntityTypeEnum EntityType { get; set; }

    public List<GenericFileUploadBaseCommand> Items { get; set; }
}
