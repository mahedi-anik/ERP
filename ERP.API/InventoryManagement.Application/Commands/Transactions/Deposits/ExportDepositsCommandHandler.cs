using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Creolytix.Base.Application.DTOs;
using Creolytix.Base.Application.DTOs.Responses;
using Creolytix.Base.Application.Extensions;
using Creolytix.Base.Application.Utilities;
using Creolytix.Base.Domain.Enums;
using Creolytix.Base.Shared.Constants;
using Creolytix.InterestManagement.Application.Services;
using Creolytix.InterestManagement.Application.Services.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using SeliseBlocks.Genesis.Framework.Infrastructure;
using static Creolytix.InterestManagement.Application.Commands.Interests.GenericExportDepositsCommandHandler;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class ExportDepositsCommandHandler(
    ILogger<ExportDepositsCommandHandler> logger,
    IValidator<ExportDepositsCommand> validator,
    IAuthenticationContextProvider authContextProvider,
    IInterestQueryDataFilterService interestDataFilterService,
    GenericExportDepositsCommandHandler genericExportDepositsCommandHandler
) : IRequestHandler<ExportDepositsCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        ExportDepositsCommand command,
        CancellationToken cancellationToken
    )
    {
        var securityContext = authContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(
                instance: command,
                cancellation: cancellationToken
            );
            validationResult.EnsureValidation();

            //Step 1: Prepare data filters. Export Point only.
            var dataFilters = await interestDataFilterService.GetInterestsForUserDataFilters(
                interestQueryParams: new InterestQueryDataFilterService.InterestQueryParams()
                {
                    InterestTypes = [InterestType.Point],
                }
            );

            // Step 2: Send the data filter to the generic export command handler which exports the interests into an excel file and sends notification.
            return await genericExportDepositsCommandHandler.HandleAsync(
                command: new GenericExportDepositsCommand(
                    Interests: [],
                    DataFilters: dataFilters,
                    ExportOption: ExportOption.TemplateAndData
                )
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                exception: ex,
                message: LoggingConstants.ERROR_MESSAGE,
                args: ex.Message
            );

            return ServiceResponse.BuildErrorResponse(
                error: ex.Message,
                requestUri: securityContext.RequestUri.ToString()
            );
        }
    }

    #endregion
}
