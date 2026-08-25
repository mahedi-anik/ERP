using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.DR;

public class GetDRsQueryValidator(IDRRepository repository) : AbstractValidator<GetDRsQuery>
{
    private readonly IDRRepository _repository = repository;
}
