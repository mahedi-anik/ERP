using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Products;

public class GetProductsByCategoryValidator(
    IProductRepository repository
) : AbstractValidator<GetProductsByCategoryQuery>
{ }
