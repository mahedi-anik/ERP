using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Domain.Entities.Accounting;
using MediatR;

namespace Accounting.Application.Commands.Vouchers;

public class CreateVoucherCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<CreateVoucherCommand, string>
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<string> Handle(
        CreateVoucherCommand request,
        CancellationToken cancellationToken
    )
    {
        var voucher = ClassExtensions.Map<Voucher>(request);

        _dbContext.Vouchers.Add(voucher);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return voucher.Id;
    }
}
