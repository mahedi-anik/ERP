using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.ProductBrands;

public class GetProductBrandQueryValidator(IProductBrandRepository repository)
    : AbstractValidator<GetProductBrandQuery>
{ }
