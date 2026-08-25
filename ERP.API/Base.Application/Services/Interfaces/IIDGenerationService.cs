using Base.Domain.Enums;

namespace Base.Application.Services.Interfaces;

public interface IIDGenerationService
{
    Task<string> GenerateIDAsync(ModuleTypeEnum moduleID);

    Task<string> GenerateIDAsync(ModuleTypeEnum moduleID, int? year, int? month, DateTime? date, bool testPurpose, params object[] instances);

    Task<string> GenerateIDAsync(ModuleTypeEnum moduleID, string replaceItemIDByThis, int? year, int? month, DateTime? date, bool testPurpose, params object[] instances);
}
