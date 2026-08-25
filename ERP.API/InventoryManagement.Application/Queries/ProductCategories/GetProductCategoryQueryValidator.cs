using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.ProductCategories;

public class GetProductCategoryQueryValidator(IProductCategoryRepository repository)
    : AbstractValidator<GetProductCategoryQuery>
{ }
