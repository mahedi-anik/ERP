using FluentValidation;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class ExportDepositsCommandValidator : AbstractValidator<ExportDepositsCommand>
{
    public ExportDepositsCommandValidator() { }
}
