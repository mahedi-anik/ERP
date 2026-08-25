using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Products;

public class GetProductQueryValidator(IProductRepository repository)
    : AbstractValidator<GetProductQuery>
{ }
