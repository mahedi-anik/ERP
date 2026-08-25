using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.BlobModule;
using Base.Domain.Entities.Company;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Companies;

public class GetCompanyQueryHandler(
    ILogger<GetCompanyQueryHandler> logger,
    GetCompanyQueryValidator validator,
    ICompanyRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IStorageService storageService,
    IMapper mapper
) : IRequestHandler<GetCompanyQuery, QueryRecordResponse<CompanyResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<CompanyResponse>> Handle(
        GetCompanyQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var companyResponse = mapper.Map<CompanyResponse>(result);
            await PrepareMemberImage(result, companyResponse);

            return QueryRecordResponse<CompanyResponse>.BuildSuccessResponse(
                companyResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<CompanyResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }

    private async Task PrepareMemberImage(Company company, CompanyResponse companyResponse)
    {
        if (company != null && !string.IsNullOrEmpty(company.LogoPath))
        {
            var (file, fileStream) = await storageService.GetFileStream(company.LogoPath);

            if (file is not null)
            {
                file.FileStream = fileStream;

                companyResponse.ImageURL = ClassExtensions.Map<FileUploadResponse>(
                    source: file,
                    propertyMappings: new Dictionary<string, string>
                    {
                        { nameof(BlobFile.Name), nameof(FileUploadResponse.FileName) },
                        { nameof(BlobFile.Extension), nameof(FileUploadResponse.FileType) },
                    }
                );
            }
        }
    }
    #endregion
}
