using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.CRM;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Customers;

public class CreateCustomerCommandHandler(
    ILogger<CreateCustomerCommandHandler> logger,
    CreateCustomerCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    ICustomerRepository repository,
    IMapper mapper
) : IRequestHandler<CreateCustomerCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        CreateCustomerCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var customer = mapper.Map<Customer>(command);

            await repository.InsertAsync(customer);

            var customerResponse = mapper.Map<CustomerResponse>(customer);

            return ServiceResponse.BuildSuccessResponse(customerResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    #endregion
}
