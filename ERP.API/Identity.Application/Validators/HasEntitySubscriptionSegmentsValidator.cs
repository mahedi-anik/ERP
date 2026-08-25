using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using FluentValidation;
using Identity.Application.DTOs;
using Identity.Application.Validators.Interfaces;

namespace Identity.Application.Validators;

public class HasEntitySubscriptionSegmentsValidator
    : AbstractValidator<IHasEntitySubscriptionSegments>
{
    public HasEntitySubscriptionSegmentsValidator(IGenericRepository genericRepository)
    {
        RuleFor(x => x.EntitySubscriptionSegments).NotNull();

        RuleFor(x => x.EntitySubscriptionSegments)
            .Must(x => x.Length != 0)
            .When(x => x.EntitySubscriptionSegments != null)
            .WithMessage($"{nameof(EntitySubscriptionSegment)} can not be empty.");
        RuleForEach(x => x.EntitySubscriptionSegments)
            .Must(x => Enum.IsDefined(enumType: typeof(EntityTypeEnum), value: x.EntityType))
            .WithMessage($"{nameof(EntityTypeEnum)} invalid.");

        RuleForEach(x => x.EntitySubscriptionSegments)
            .MustAsync(
                async (segment, _) =>
                {
                    return segment.EntityType switch
                    {
                        EntityTypeEnum.Organization =>
                            await genericRepository.ExistAsync<Organization>(id: segment.EntityId),
                        EntityTypeEnum.Role => await genericRepository.ExistAsync<AppRole>(
                            id: segment.EntityId
                        ),
                        //EntityTypeEnum.Member => await genericRepository.ExistAsync<Member>(
                        //    id: segment.EntityId
                        //),
                        _ => false,
                    };
                }
            )
            .WithMessage($"{nameof(EntitySubscriptionSegment.EntityId)} invalid.");
    }
}
