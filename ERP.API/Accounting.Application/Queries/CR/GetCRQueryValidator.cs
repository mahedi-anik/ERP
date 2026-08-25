using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.CR;

public class GetCRQueryValidator(ICRRepository repository) : AbstractValidator<GetCRQuery>
{
    private readonly ICRRepository _repository = repository;
}
