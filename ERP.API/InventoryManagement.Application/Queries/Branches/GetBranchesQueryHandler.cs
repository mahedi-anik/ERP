using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Branches;

public class GetBranchesQueryHandler(
    ILogger<GetBranchesQueryHandler> logger,
    GetBranchesQueryValidator validator,
    IBranchRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetBranchesQuery, QueryRecordsResponse<BranchResponse>>
{
    public async Task<QueryRecordsResponse<BranchResponse>> Handle(
        GetBranchesQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetBranches(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var branchResponse = mapper.Map<BranchResponse[]>(result.branches);

            return QueryRecordsResponse<BranchResponse>.BuildSuccessResponse(
                count: result.Count,
                records: branchResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<BranchResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
