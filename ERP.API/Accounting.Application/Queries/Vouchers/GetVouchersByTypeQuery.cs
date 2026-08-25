using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;
using MediatR;

namespace Accounting.Application.Queries.Vouchers;

public class GetVouchersByTypeQuery(VoucherType voucherType) : IRequest<List<Voucher>>
{
    public VoucherType VoucherType { get; set; } = voucherType;
}
