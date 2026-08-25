using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Customers;

public class UpdateCustomerCommandHandler(
    ILogger<UpdateCustomerCommandHandler> logger,
    UpdateCustomerCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    ICustomerRepository repository,
    IMapper mapper
) : IRequestHandler<UpdateCustomerCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var customer = await repository.FindAsync(command.Id);

            mapper.Map(command, customer);

            await repository.UpdateAsync(customer);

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
