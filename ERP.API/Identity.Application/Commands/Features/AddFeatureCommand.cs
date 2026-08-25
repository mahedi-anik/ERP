using Base.Application.DTOs.Responses;
using Base.Domain.Entities.Identity;
using MediatR;

namespace Identity.Application.Commands.Features;

public class AddFeatureCommand : IRequest<ServiceResponse>
{
    public string Name { get; set; } = string.Empty;

    public static AppFeature Map(AddFeatureCommand command)
    {
        return new AppFeature()
        {
            Name = command.Name,
        };
    }
}
