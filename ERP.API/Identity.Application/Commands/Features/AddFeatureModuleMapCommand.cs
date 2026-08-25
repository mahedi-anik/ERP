using Base.Application.DTOs.Responses;
using Base.Domain.Entities.Identity;
using MediatR;

namespace Identity.Application.Commands.Features;

public class AddFeatureModuleMapCommand : IRequest<ServiceResponse>
{
    public string FeatureId { get; set; } = string.Empty;

    public string ModuleId { get; set; } = string.Empty;


    public static FeatureModuleMap Map(AddFeatureModuleMapCommand command, AuthenticationContext authenticationContext)
    {
        return new FeatureModuleMap()
        {
            FeatureId = command.FeatureId,
            ModuleId = command.ModuleId,
        };
    }
}
