using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Suppliers;

public class UpdateSupplierCommand : CreateSupplierCommand, IRequest<ServiceResponse>
{
    public string Id { get; set; }
}
