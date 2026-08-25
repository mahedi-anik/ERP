using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.CustomerCategories;

public class GetCustomerCategoryQueryValidator(ICustomerCategoryRepository repository)
    : AbstractValidator<GetCustomerCategoryQuery>
{ }
