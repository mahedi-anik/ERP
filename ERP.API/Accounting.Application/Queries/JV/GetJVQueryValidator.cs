using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.JV;

public class GetJVQueryValidator(IJVRepository repository) : AbstractValidator<GetJVQuery>
{
    private readonly IJVRepository _repository = repository;
}
