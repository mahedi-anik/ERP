using Base.Application.DTOs.Responses;
using MediatR;

namespace Base.Application.Commands;

public class GenericFileUploadCommand : GenericFileUploadBaseCommand, IRequest<ServiceResponse>
{
}
