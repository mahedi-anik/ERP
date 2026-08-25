using Base.Domain.Entities.Accounting;
using MediatR;

namespace Accounting.Application.Queries.Vouchers;

public class GetVoucherQuery(Guid id) : IRequest<Voucher>
{
    public Guid Id { get; set; } = id;
}
