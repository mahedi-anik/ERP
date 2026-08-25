using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.DR;

public class GetDRQueryValidator(IDRRepository repository) : AbstractValidator<GetDRQuery>
{
    private readonly IDRRepository _repository = repository;
}
