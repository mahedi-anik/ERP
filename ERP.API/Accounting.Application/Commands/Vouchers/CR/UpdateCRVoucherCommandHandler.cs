using System.Data;
using Accounting.Application.Services.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Accounting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.Vouchers.CR;

public class UpdateCRVoucherCommandHandler(
    ILogger<UpdateCRVoucherCommandHandler> logger,
    UpdateCRVoucherCommandValidators validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository,
    IAccountingTransactionGeneratorService accountingTransactionGeneratorService
) : IRequestHandler<UpdateCRVoucherCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateCRVoucherCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            await genericRepository.BeginTransactionAsync();

            var voucher = await PrepareVoucher(command);

            await genericRepository.UpdateAsync(voucher);

            await accountingTransactionGeneratorService.DoCreditVoucherTransaction(
                voucher: voucher
            );

            await genericRepository.CommitAsync();

            return ServiceResponse.BuildSuccessResponse(true, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);

            await genericRepository.RollbackAsync();
            throw;
        }
    }

    private async Task<Voucher> PrepareVoucher(UpdateCRVoucherCommand command)
    {
        // Decide whether to include FeatureRoleMaps or not
        Func<IQueryable<Voucher>, IIncludableQueryable<Voucher, object>> includes = query =>
            query.Include(r => r.Items);

        var voucher =
            await genericRepository.FindAsync(id: command.Id, includes: includes)
            ?? throw new DataException("Invalid Voucher.");

        // Remove existing items from the voucher
        genericRepository.RemoveRange(voucher.Items);

        ClassExtensions.MapProperties(
            source: command,
            destination: voucher,
            excludedProperties:
            [
                nameof(Voucher.Id),
                nameof(Voucher.VoucherNo),
                nameof(Voucher.Items),
            ]
        );

        foreach (var voucherItem in command.Items)
        {
            var lineItem = ClassExtensions.Map<VoucherItem>(source: voucherItem);
            voucher.Items.Add(lineItem);
        }

        return voucher;
    }

    #endregion
}
