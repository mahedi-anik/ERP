using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.CRM;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.CustomerCategories;

public class UpdateCustomerCategoryHandler(
    ILogger<UpdateCustomerCategoryHandler> logger,
    UpdateCustomerCategoryValidator validator,
    ICustomerCategoryRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateCustomerCategoryCommand, ServiceResponse>
{

    #region Methods
    public async Task<ServiceResponse> Handle(
        UpdateCustomerCategoryCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();
            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var category = mapper.Map<CustomerCategory>(
                command
            );

            var result = await repository.UpdateCustomerCategory(category);
            var categoryResponse = mapper.Map<CustomerCategoryResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                categoryResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
    #endregion
}
