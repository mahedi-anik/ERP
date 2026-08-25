using Accounting.Application.Services.Interfaces;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Commands.Vouchers.CR;

public class AddCRVoucherCommandHandler(
    ILogger<AddCRVoucherCommandHandler> logger,
    AddCRVoucherCommandValidators validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository,
    IIDGenerationService idGenerationService,
    IAccountingTransactionGeneratorService accountingTransactionGeneratorService
) : IRequestHandler<AddCRVoucherCommand, ServiceResponse>
{
    #region methods

    public async Task<ServiceResponse> Handle(
        AddCRVoucherCommand command,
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

            await genericRepository.InsertAsync(voucher);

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

    private async Task<Voucher> PrepareVoucher(AddCRVoucherCommand command)
    {
        var voucher = ClassExtensions.Map<Voucher>(
            source: command,
            excludedProperties: [nameof(Voucher.Items)]
        );

        foreach (var voucherItem in command.Items)
        {
            var lineItem = ClassExtensions.Map<VoucherItem>(source: voucherItem);
            //lineItem.Amount =
            //    voucherItem.CRAmount > 0 ? voucherItem.CRAmount : voucherItem.DRAmount;
            //lineItem.Effect =
            //    voucherItem.CRAmount > 0
            //        ? Base.Domain.Enums.VoucherItemEffect.Credit
            //        : Base.Domain.Enums.VoucherItemEffect.Debit;
            voucher.Items.Add(lineItem);
        }

        var currentDate = DateTime.Now;
        var voucherNo = await idGenerationService.GenerateIDAsync(
            ModuleTypeEnum.Accounts_Voucher_CR,
            currentDate.Year,
            currentDate.Month,
            currentDate,
            false
        );

        voucher.VoucherNo = voucherNo;

        return voucher;
    }

    #endregion
}
