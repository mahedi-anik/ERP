namespace Accounting.Application.Commands.Vouchers.CR;

public class UpdateCRVoucherCommand : AddCRVoucherCommand
{
    public string Id { get; set; } = string.Empty;
}
