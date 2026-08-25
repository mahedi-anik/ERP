using Accounting.Application.Commands.Vouchers;
using Base.Domain.Enums;
using FluentValidation;

public class CreateVoucherCommandValidator : AbstractValidator<CreateVoucherCommand>
{
    public CreateVoucherCommandValidator()
    {
        RuleFor(v => v.PartyName).NotEmpty().WithMessage("Party name is required.");

        RuleFor(v => v.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero.");

        RuleFor(v => v.Account).NotEmpty().WithMessage("Account is required.");

        When(
            v => v.PaymentMode == PaymentMode.Cheque,
            () =>
            {
                RuleFor(v => v.ChequeNumber)
                    .NotEmpty()
                    .WithMessage("Cheque number is required for cheque payments.")
                    .Matches(@"^\d{6,}$")
                    .WithMessage("Invalid cheque number format.");
            }
        );

        When(
            v => v.PaymentMode == PaymentMode.BankTransfer || v.PaymentMode == PaymentMode.UPI,
            () =>
            {
                RuleFor(v => v.TransactionId)
                    .NotEmpty()
                    .WithMessage("Transaction ID is required for bank transfers and UPI.");
            }
        );
    }
}
