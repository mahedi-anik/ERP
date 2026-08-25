using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.JV;

public class GetJVsQueryValidator(IJVRepository repository) : AbstractValidator<GetJVsQuery>
{
    private readonly IJVRepository _repository = repository;
}
