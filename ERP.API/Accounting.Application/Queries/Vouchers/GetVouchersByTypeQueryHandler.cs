using Application.DataModel.Context;
using Base.Domain.Entities.Accounting;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Queries.Vouchers;

public class GetVouchersByTypeQueryHandler(ApplicationDbContext dbContext)
    : IRequestHandler<GetVouchersByTypeQuery, List<Voucher>>
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<List<Voucher>> Handle(
        GetVouchersByTypeQuery request,
        CancellationToken cancellationToken
    )
    {
        return await _dbContext
            .Vouchers.Where(v => v.VoucherType == request.VoucherType)
            .ToListAsync(cancellationToken);
    }
}
