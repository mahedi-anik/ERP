using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Companies;

public class UpdateCompanyValidator : AbstractValidator<UpdateCompanyCommand>
{
    private readonly ICompanyRepository _repository;

    public UpdateCompanyValidator(ICompanyRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.CompanyName).NotNull().NotEmpty();

    }

}
