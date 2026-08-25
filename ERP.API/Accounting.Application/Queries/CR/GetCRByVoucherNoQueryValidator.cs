using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.CR;

public class GetCRByVoucherNoQueryValidator(ICRRepository repository)
    : AbstractValidator<GetCRByVoucherNoQuery> { }
