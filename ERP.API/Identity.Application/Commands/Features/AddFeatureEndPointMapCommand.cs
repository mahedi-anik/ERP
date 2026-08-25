using Base.Application.DTOs.Responses;
using Base.Domain.Entities.Identity;
using MediatR;

namespace Identity.Application.Commands.Features;

public class AddFeatureEndpointMapCommand : IRequest<ServiceResponse>
{
    public string FeatureId { get; set; } = string.Empty;

    public string Controller { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string ResourcePath { get; set; } = string.Empty;

    public static FeatureEndpointMap Map(AddFeatureEndpointMapCommand command, AuthenticationContext authenticationContext)
    {
        return new FeatureEndpointMap()
        {
            FeatureId = command.FeatureId,
            Action = command.Action,
            Controller = command.Controller,
            ResourcePath = command.ResourcePath,
        };
    }
}
