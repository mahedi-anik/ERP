using Application.DataModel.Context;
using Base.Domain.Entities.Accounting;
using MediatR;

namespace Accounting.Application.Queries.Vouchers;

public class GetVoucherQueryHandler(ApplicationDbContext dbContext)
    : IRequestHandler<GetVoucherQuery, Voucher>
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<Voucher> Handle(GetVoucherQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.Vouchers.FindAsync(request.Id);
    }
}
