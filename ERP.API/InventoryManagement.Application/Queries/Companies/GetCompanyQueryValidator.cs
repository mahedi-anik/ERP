using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Companies;

public class GetCompanyQueryValidator(ICompanyRepository repository)
    : AbstractValidator<GetCompanyQuery>
{ }
