using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.CR;

public class GetCRsQueryValidator(ICRRepository repository) : AbstractValidator<GetCRsQuery>
{
    private readonly ICRRepository _repository = repository;
}
