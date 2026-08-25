using Base.Domain.Entities.MasterData;

namespace Identity.Application.Services.Interfaces;

public interface IOrganizationFieldCountService
{
    Task<FieldCount[]> PrepareFieldCounts(string organizationId);
}