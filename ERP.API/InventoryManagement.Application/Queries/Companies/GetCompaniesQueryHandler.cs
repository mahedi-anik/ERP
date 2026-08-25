using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Companies;

public class GetCompaniesQueryHandler(
    ILogger<GetCompaniesQueryHandler> logger,
    GetCompaniesQueryValidator validator,
    ICompanyRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetCompaniesQuery, QueryRecordsResponse<CompanyResponse>>
{
    public async Task<QueryRecordsResponse<CompanyResponse>> Handle(
        GetCompaniesQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetCompanies(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var companyResponse = mapper.Map<CompanyResponse[]>(result.companies);

            return QueryRecordsResponse<CompanyResponse>.BuildSuccessResponse(
                count: result.Count,
                records: companyResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<CompanyResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
